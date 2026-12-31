using FoxEngine.Formats;
using FoxEngine.Resource;
using PackageInfo = FoxEngine.Formats.PackageInfo;

namespace FoxEngine.Mounts;

/// <summary>
/// What both Metal Gear Solid V mounts share once their files are indexed: registering every model and texture as an
/// s&amp;box resource, and the textures and materials those models are drawn with. A game file "/Assets/tpp/x/y.fmdl"
/// becomes <c>mount://&lt;ident&gt;/Assets/tpp/x/y.vmdl</c>, an .ftex <c>mount://&lt;ident&gt;/Assets/.../name.vtex</c>
/// (see <see cref="PropCatalog"/>).
/// </summary>
public abstract class FoxMount : BaseGameMount
{
	/// <summary>Textures are loaded at most this many pixels across (the games go up to 8192), to keep video memory sane.</summary>
	internal const int MaxTextureSize = 2048;

	/// <summary>Every file the mount can see, by archive hash and (when the dictionary knows it) by path.</summary>
	internal FileIndex Files { get; private protected set; }

	/// <summary>Every file inside every package, by inner path and by type.</summary>
	internal PackageIndex Packages { get; private protected set; }

	/// <summary>Finds the textures models refer to (archives, packages, the .pftxs next to a model's package).</summary>
	internal TextureLibrary Textures { get; private set; }

	/// <summary>The game's form variations, used to dress props the way the game does by default (null when unused).</summary>
	internal FormVariationLibrary Variations { get; private set; }

	/// <summary>
	/// Fills the flat-white colours the game dresses from outside a model (the avatar's hair, the chopper's photo wall;
	/// see <see cref="TableDressing"/>), for props and people. Made on first use; null when <see cref="Variations"/> is.
	/// </summary>
	internal TableDressing Dressing => dressing?.Value;
	Lazy<TableDressing> dressing;

	/// <summary>
	/// Whether props get their default form variation's textures. TPP needs it (animal coats and weapon paint are
	/// white placeholders without it); GZ's variation paths are scrambled and no GZ model needs one.
	/// </summary>
	protected virtual bool UsesFormVariations => false;

	/// <summary>The material and texture role names models are read with (Phantom Pain stores only their hashes).</summary>
	internal static FmdlNames ModelNames => modelNames.Value;
	static readonly Lazy<FmdlNames> modelNames = new( FmdlNames.CreateDefault );

	/// <summary>The game's people and animals, registered as models and spawn-menu NPCs (see <see cref="RegisterCharacters"/>).</summary>
	internal CharacterCatalog Characters { get; private set; }

	/// <summary>
	/// The character list whose resources (textures, models, prefabs) are all registered: set as registering ends, so a
	/// static lookup (<see cref="Resource.MgsvBodyInfo"/>) knows a texture it can't find isn't merely not added yet.
	/// </summary>
	internal volatile CharacterCatalog RegisteredCharacters;

	/// <summary>
	/// The saved index's stamp (<see cref="MountIndex.Stamp"/>), set by the game's Mount before <see cref="RegisterResources"/>;
	/// null when the index couldn't be saved. The character list is kept under it.
	/// </summary>
	private protected string IndexStamp { get; set; }

	/// <summary>The game's install folder (read only), or null where the mount doesn't offer it.</summary>
	internal virtual BaseFileSystem GameFileSystem => null;

	/// <summary>Short name for log lines, e.g. "MGSV TPP mount".</summary>
	internal abstract string LogName { get; }

	/// <summary>Which game this is; it picks where content is looked up (<see cref="Content"/>).</summary>
	internal virtual FoxGame Game => FoxGame.Tpp;

	/// <summary>The game's asset roots (Survive: /Assets/ssd/, then The Phantom Pain's /Assets/tpp/).</summary>
	internal FoxContent Content => FoxContent.For( Game );

	/// <summary>Ground Zeroes: its clip names hash the older way and its motion sets differ (see <see cref="MotionCatalog"/>).</summary>
	internal bool GroundZeroes => Game == FoxGame.Gz;

	/// <summary>
	/// The characters' core animations (<see cref="MotionCatalog"/>), read and decoded once per archive and clip for this
	/// mount and shared by every character on the same rig. Made on first use.
	/// </summary>
	internal MotionLibrary Motions
	{
		get
		{
			lock ( motionsLock )
				return motions ??= new MotionLibrary( ReadGameFile, Game );
		}
	}
	MotionLibrary motions;
	readonly object motionsLock = new();

	/// <summary>A game file by path, from a package or an archive; null when there's none.</summary>
	byte[] ReadGameFile( string path )
	{
		if ( Packages is { } packages && packages.TryGet( path, out var packaged ) ) return packages.Read( packaged );
		return Files is { } files && files.TryGet( path, out var location ) ? location.Read() : null;
	}

	/// <summary>How the game's materials shine, read on first use; null (with a warning) when it can't be read: nothing is metal then.</summary>
	internal MaterialTable Shines
	{
		get
		{
			lock ( shinesLock )
			{
				if ( shinesRead || Files is null ) return shines;
				shinesRead = true;
				try
				{
					shines = MaterialTable.Read( Files, Game );
					if ( shines is null ) Log.Warning( $"{LogName}: the game's material table isn't in its archives; nothing will look metal" );
				}
				catch ( Exception e )
				{
					Log.Warning( e, $"{LogName}: couldn't read the game's material table; nothing will look metal" );
				}
				return shines;
			}
		}
	}
	MaterialTable shines;
	bool shinesRead;
	readonly object shinesLock = new();

	/// <summary>Names of mesh groups, for The Phantom Pain's and Survive's models. Only props' parts are named with them (<see cref="PropLoader"/>).</summary>
	internal static FmdlNames MeshGroupNames => meshGroupNames.Value;
	static readonly Lazy<FmdlNames> meshGroupNames = new( () =>
	{
		var names = new FmdlNames();
		names.AddRange( Dictionaries.Lines( GameLayout.MeshGroupDictionary ) );
		return names;
	} );

	readonly Dictionary<string, FtexLoader> textureLoaders = new();
	readonly PropMaterials materials;

	protected FoxMount()
	{
		materials = new PropMaterials( this );
	}

	/// <summary>
	/// Registers every model in the packages and every named texture, once <see cref="Files"/> and <see cref="Packages"/>
	/// are set. Textures are helpers (hidden from the asset browser); models are listed on the spawn menu's Props page
	/// under the game, by folder, except the obvious non-props <see cref="PropCatalog.IsHidden"/> picks out and the
	/// head, face and hair models the assembled people wear (<see cref="CharacterCatalog.CoveredPieces"/>). Then the
	/// assembled people themselves (<see cref="RegisterCharacters"/>).
	/// </summary>
	protected void RegisterResources( MountContext context )
	{
		var timer = System.Diagnostics.Stopwatch.StartNew();
		RegisteredCharacters = null;
		Textures = new TextureLibrary( Files, Packages );
		// Read on first use (about half a second, once). Not started in the background from here: s&box runs Mount in a
		// short-lived task pump, and a GameTask finishing after Mount returns posts back to the disposed pump and crashes.
		Variations = UsesFormVariations ? new FormVariationLibrary( Files, Packages ) : null;
		dressing = Variations is null ? null : new Lazy<TableDressing>( CreateDressing, isThreadSafe: true );
		var taken = new HashSet<string>( StringComparer.OrdinalIgnoreCase );

		// The character list first: the pieces it puts on people stay off the Props page
		long charactersMs = timer.ElapsedMilliseconds;
		bool reused = false;
		try
		{
			Characters = MountIndex.Characters( Ident, IndexStamp, Content, Files, Packages, () => Dressing, out reused );
		}
		catch ( Exception e )
		{
			Log.Warning( e, $"{LogName}: couldn't build the character list; no assembled people this time" );
			Characters = new CharacterCatalog();
		}
		charactersMs = timer.ElapsedMilliseconds - charactersMs;
		var worn = Characters.CoveredPieces();

		// Textures in the archives, then the few inside packages; first copy of a path wins
		int textures = 0;
		foreach ( var file in Files.InPriorityOrder )
		{
			if ( file.Entry.Extension != "ftex" || file.Entry.Name is null ) continue;
			if ( AddTexture( context, TextureLibrary.FromArchive( file ), file.Entry.Name, taken ) ) textures++;
		}
		foreach ( var file in Packages.WithExtension( "ftex" ) )
			if ( file.Named && AddTexture( context, TextureLibrary.FromPackage( file ), file.Path, taken ) ) textures++;
		// The UI layouts drawn as textures, for player addons' HUDs (ui/<folder>/<layout>.vtex, UifTextureLoader)
		int layouts = Resource.UifTextureLoader.Register( this, context, taken );
		if ( layouts > 0 ) Log.Info( $"{LogName}: registered {layouts} UI layouts as textures" );
		// The UI fonts' atlases and glyphs, for player addons' HUD numbers (ui/font/<font>.vtex, UiFontLoader)
		int fonts = Resource.UiFontLoader.Register( this, context, taken );
		if ( fonts > 0 ) Log.Info( $"{LogName}: registered {fonts} UI fonts" );

		// Models: the package index already keeps only the first copy of each path (copies of a model never differ)
		int models = 0, hidden = 0, elsewhere = 0;
		foreach ( var file in Packages.WithExtension( "fmdl" ) )
		{
			var path = PropCatalog.ResourcePath( file.Path, file.Named );
			if ( !taken.Add( path + ".vmdl" ) ) continue;
			// The Phantom Pain's UAV is listed as its own model instead (UavLoader): the static one draws both weapons
			bool hide = PropCatalog.IsHidden( file.Path, file.Named ) || worn.Contains( file.Path ) || Game == FoxGame.Tpp && UavModel.IsModel( file.Path );
			if ( !hide && ListedByAnotherMount( file.Path ) ) { hide = true; elsewhere++; }
			if ( hide ) hidden++;
			context.Add( ResourceType.Model, path, new PropLoader( file ) { Flags = hide ? ResourceFlags.DeveloperOnly : default } );
			models++;
		}

		SharedCharacters = 0;
		int people = RegisterCharacters( context, taken );
		// The Phantom Pain's enemy UAV (stage 3e): a model of its own and an NPC entry
		if ( Game == FoxGame.Tpp && UavPrefab.Register( context, Ident, taken ) is { } uav ) { prefabIcons.Add( uav ); people++; }
		// The weapons (stage 5a): assembled from their parts, on the Props page under "weapons/"
		int weapons = WeaponModels.Register( this, context, taken );
		// Survive's player weapons (stage S5): melee, bows, guns and throwables, with the game's numbers
		if ( Game == FoxGame.Survive ) weapons += Resource.SurviveWeaponRegistry.Register( this, context, taken );
		// The vehicles (stage 6): the game's bodies, drivable, on the Entities page
		int vehicles = Game == FoxGame.Tpp ? VehiclePrefab.Register( this, context, taken ) : 0;
		if ( vehicles > 0 ) Log.Info( $"{LogName}: registered {vehicles} vehicles" );
		// The levels (stage 4)
		int maps = MapScene.Register( this, context, taken );
		if ( maps > 0 ) Log.Info( $"{LogName}: registered {maps} maps" );
		var iconTimer = System.Diagnostics.Stopwatch.StartNew();
		int icons = CachePrefabIcons();
		if ( icons > 0 ) Log.Info( $"{LogName}: cached {icons} NPC icons from their models' thumbnails in {iconTimer.ElapsedMilliseconds} ms" );

		Log.Info( $"{LogName}: registered {models} models ({hidden} hidden from the spawn menu, {worn.Count} of them heads, faces and hair the people wear, {elsewhere} listed by another game's mount), "
			+ $"{textures} textures, {weapons} weapons and {people} people{( SharedCharacters > 0 ? $" ({SharedCharacters} more listed by another game's mount)" : "" )} in {timer.ElapsedMilliseconds} ms (character list {( reused ? "reopened" : "built" )} in {charactersMs} ms: {Characters})" );
		foreach ( var problem in Characters.Problems.Distinct().Take( 10 ) ) Log.Info( $"{LogName}: character list: {problem}" );
		RegisteredCharacters = Characters;
	}

	/// <summary>
	/// True for a model another installed game's mount already lists on the spawn menu unchanged; it is registered but kept
	/// off this game's Props page (Survive: the Phantom Pain props it ships again, see <see cref="PropCatalog.IsSharedWithTpp"/>).
	/// </summary>
	protected virtual bool ListedByAnotherMount( string gamePath ) => false;

	/// <summary>
	/// True for a character another installed game's mount already lists (Survive: the Phantom Pain's animals and people
	/// it ships again, see <see cref="CharacterCatalog.IsSharedWithTpp"/>). Its model is still registered, hidden, and it
	/// gets no NPC entry.
	/// </summary>
	protected virtual bool CharacterListedByAnotherMount( CharacterRecipe recipe ) => false;

	/// <summary>The dressing, with the soldier tables' body order to break ties when they can be read.</summary>
	TableDressing CreateDressing()
	{
		SoldierTableSet tables = null;
		try
		{
			tables = SoldierTables.Read( Files, new List<string>(), Content );
		}
		catch ( Exception e ) when ( e is InvalidDataException or LuaDataException or ArgumentException or IndexOutOfRangeException or InvalidCastException )
		{
			Log.Info( $"{LogName}: soldier tables unreadable for the table dressing ({e.Message}); ties go by name" );
		}
		return new TableDressing( Files, Packages, Variations, Textures, tables, Content );
	}

	/// <summary>
	/// Each person and animal in <see cref="Characters"/> twice:
	/// <list type="bullet">
	/// <item>a model at <c>mount://&lt;ident&gt;/&lt;id&gt;.vmdl</c> (<see cref="CharacterLoader"/>), listed on the Props page
	/// under "characters/&lt;group&gt;" by file name: it spawns standing in its bind pose as one rigid prop, carries the
	/// character's core animations ("idle", "walk", ...: <see cref="MotionCatalog"/>), and its "ragdoll.vmdl" child is the
	/// jointed version;</item>
	/// <item>an NPC prefab at <c>mount://&lt;ident&gt;/npcs/&lt;group&gt;/&lt;title&gt;.prefab</c> (<see cref="CharacterPrefab"/>),
	/// listed on the NPCs page under the game by title: it spawns the character standing and playing its idle, and it
	/// turns into the ragdoll when hurt (characters without animations spawn the ragdoll, which falls).</item>
	/// </list>
	/// Returns how many were registered.
	/// </summary>
	int RegisterCharacters( MountContext context, HashSet<string> taken )
	{
		int count = 0;
		prefabIcons.Clear();
		lock ( SoldierPrefabs ) SoldierPrefabs.Clear();
		lock ( AnimalPrefabs ) AnimalPrefabs.Clear();
		lock ( CreaturePrefabs ) CreaturePrefabs.Clear();
		foreach ( var recipe in Characters.Recipes )
		{
			if ( !taken.Add( recipe.Id + ".vmdl" ) ) continue;
			if ( CharacterListedByAnotherMount( recipe ) )
			{
				context.Add( ResourceType.Model, recipe.Id, new CharacterLoader( recipe, animate: true ) { Flags = ResourceFlags.DeveloperOnly } );
				SharedCharacters++;
				continue;
			}
			context.Add( ResourceType.Model, recipe.Id, new CharacterLoader( recipe, animate: true ) );

			string group = Slug( recipe.Group ?? "other" );
			string name = Slug( recipe.Title ?? System.IO.Path.GetFileName( recipe.Id ) );
			string prefab = $"npcs/{group}/{name}";
			for ( int n = 2; !taken.Add( prefab + ".prefab" ); n++ ) prefab = $"npcs/{group}/{name}_{n}";
			var loader = new CharacterPrefab( recipe, $"mount://{Ident}/{recipe.Id}.vmdl" );
			prefabIcons.Add( ($"mount://{Ident}/{prefab}.prefab", $"mount://{Ident}/{recipe.Id}.vmdl") );
			loader.Tags.Add( "npc" );
			context.Add( ResourceType.PrefabFile, prefab, loader );
			if ( recipe.Group == "Soldiers" ) lock ( SoldierPrefabs ) SoldierPrefabs.Add( (recipe.Id, $"mount://{Ident}/{prefab}.prefab") );
			if ( recipe.Group == "Animals" ) lock ( AnimalPrefabs ) AnimalPrefabs.Add( (recipe.Id, $"mount://{Ident}/{prefab}.prefab") );
			if ( Game == FoxGame.Survive && recipe.Group is "Wanderers" or "Creatures" or "Bosses" ) lock ( CreaturePrefabs ) CreaturePrefabs.Add( (recipe.Id, $"mount://{Ident}/{prefab}.prefab") );
			count++;
		}
		return count;
	}

	/// <summary>The soldiers' NPC prefabs this mount registered (recipe id, prefab path): vehicles' crews are picked from them.</summary>
	internal readonly List<(string Id, string Prefab)> SoldierPrefabs = new();

	/// <summary>The animals' likewise: a level's herds are picked from them.</summary>
	internal readonly List<(string Id, string Prefab)> AnimalPrefabs = new();

	/// <summary>Metal Gear Survive's wanderers, creatures and bosses likewise.</summary>
	internal readonly List<(string Id, string Prefab)> CreaturePrefabs = new();

	/// <summary>Each NPC prefab and the model it shows, for <see cref="CachePrefabIcons"/>.</summary>
	internal readonly List<(string Prefab, string Model)> prefabIcons = new();

	/// <summary>
	/// Gives every NPC prefab whose model already has a saved spawn-menu thumbnail that same thumbnail, saved under the
	/// prefab's own key. The engine renders a prefab's icon from its PreviewModel but never saves it, so without this the
	/// NPCs page builds every prefab (assembling the whole character, about a second each) every session just to show an
	/// icon it already has. Same key as the engine's ThumbnailCache for a mount path: "preview/icons/&lt;md5 of the path&gt;.png".
	/// Returns how many were copied.
	/// </summary>
	int CachePrefabIcons()
	{
		int copied = 0;
		try
		{
			foreach ( var (prefab, model) in prefabIcons )
			{
				string prefabKey = IconKey( prefab );
				if ( FileSystem.Cache.TryGet( prefabKey, out _ ) ) continue;
				if ( !FileSystem.Cache.TryGet( IconKey( model ), out var png ) || png is not { Length: > 0 } ) continue;
				FileSystem.Cache.Set( prefabKey, png );
				copied++;
			}
		}
		catch ( Exception e )
		{
			Log.Info( $"{LogName}: NPC icons not cached ({e.Message})" );
		}
		return copied;
	}

	static string IconKey( string path ) => $"preview/icons/{path.ToLowerInvariant().Md5()}.png";

	/// <summary>Characters <see cref="CharacterListedByAnotherMount"/> kept off the NPCs page in the last registration.</summary>
	int SharedCharacters;

	/// <summary>"Soviet soldier (A), rifleman 00, male" as "soviet_soldier_a_rifleman_00_male".</summary>
	static string Slug( string text )
	{
		var builder = new System.Text.StringBuilder( text.Length );
		foreach ( char c in text.ToLowerInvariant() )
		{
			if ( char.IsAsciiLetterOrDigit( c ) ) builder.Append( c );
			else if ( builder.Length > 0 && builder[^1] != '_' ) builder.Append( '_' );
		}
		return builder.ToString().TrimEnd( '_' );
	}

	bool AddTexture( MountContext context, FtexSource source, string gamePath, HashSet<string> taken )
	{
		var path = PropCatalog.ResourcePath( gamePath );
		if ( !taken.Add( path + ".vtex" ) ) return false;
		var loader = new FtexLoader( source ) { Flags = ResourceFlags.DeveloperOnly };
		context.Add( ResourceType.Texture, path, loader );
		lock ( textureLoaders ) textureLoaders.TryAdd( source.Key, loader );
		return true;
	}

	/// <summary>The registered texture resource for a texture, or null when it isn't one (textures only found in a .pftxs).</summary>
	internal FtexLoader TextureLoaderFor( FtexSource source )
	{
		lock ( textureLoaders )
			return textureLoaders.TryGetValue( source.Key, out var loader ) ? loader : null;
	}

	/// <summary>The material a prop surface is drawn with (shared by every model that draws the same way).</summary>
	internal Material GetMaterial( PropSurface surface, PackageInfo package, List<string> problems, RainOnMap rain = null, Vector4 sway = default, MaterialScope scope = null ) => materials.Get( surface, package, problems, rain, sway, scope );

	/// <summary>On a worker: the textures that material will want (<see cref="PropMaterials.Wanted"/>).</summary>
	internal IEnumerable<FtexSource> TexturesOf( PropSurface surface, PackageInfo package, Vector4 sway, MaterialScope scope ) => materials.Wanted( surface, package, sway, scope );

	/// <summary>Textures read ahead on a worker, by key, for when the engine asks for them.</summary>
	readonly Dictionary<string, byte[]> readAhead = new();

	/// <summary>On a worker: reads a texture that will be wanted soon. False when it is waiting already.</summary>
	internal bool ReadAhead( FtexSource source )
	{
		lock ( readAhead )
			if ( !readAhead.TryAdd( source.Key, null ) ) return false;
		byte[] dds = null;
		try { dds = Textures.ToDds( source, MaxTextureSize, out _ ); }
		catch ( Exception e ) when ( e is InvalidDataException or IOException or ArgumentException or IndexOutOfRangeException ) { }
		lock ( readAhead )
		{
			if ( dds is null ) readAhead.Remove( source.Key );
			else readAhead[source.Key] = dds;
		}
		return dds is not null;
	}

	/// <summary>Lets go of what was read ahead and nobody asked for.</summary>
	internal void ForgetAhead( IEnumerable<string> keys )
	{
		lock ( readAhead ) foreach ( var key in keys ) readAhead.Remove( key );
	}

	/// <summary>A level's decal or road (<see cref="PropMaterials.Decal"/>).</summary>
	internal Material GetDecal( FtexSource color, FtexSource normal, FtexSource specular, List<string> problems, RainOnMap rain, MaterialScope scope = null ) => materials.Decal( color, normal, specular, problems, rain, scope );

	/// <summary>
	/// Converts a texture to an engine texture (largest levels above <see cref="MaxTextureSize"/> left out). Null for cube
	/// maps and volume textures, which props don't use, but for a small colour lookup volume, which comes as a 2D strip
	/// (<see cref="TextureLibrary.VolumeStrip"/>). Throws on damaged data.
	/// </summary>
	internal Texture CreateTexture( FtexSource source )
	{
		byte[] dds;
		lock ( readAhead ) if ( readAhead.TryGetValue( source.Key, out dds ) && dds is not null ) readAhead.Remove( source.Key );
		dds ??= Textures.ToDds( source, MaxTextureSize, out _ );
		return dds is null ? null : Sandbox.Mounting.TextureLoader.FromDds( dds );
	}

	/// <summary>Forgets every registered loader, texture and material (the engine drops the resources themselves).</summary>
	protected void ClearResources()
	{
		lock ( textureLoaders ) textureLoaders.Clear();
		Resource.WeaponModels.Forget( Ident );
		materials.Clear();
		lock ( readAhead ) readAhead.Clear();
		Characters = null;
		lock ( motionsLock ) motions = null;
		lock ( shinesLock ) { shines = null; shinesRead = false; }
		IndexStamp = null;
		Textures = null;
		Variations = null;
		dressing = null;
	}
}
