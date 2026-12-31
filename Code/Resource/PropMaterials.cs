using FoxEngine.Formats;
using FoxEngine.Mounts;
using PackageInfo = FoxEngine.Formats.PackageInfo;

namespace FoxEngine.Resource;

/// <summary>A level's rain, for its materials: where the sky is open. The picture is filled in once the level is built.</summary>
internal sealed class RainOnMap( Texture roofs, Vector4 area )
{
	public void Set( Material material )
	{
		material.Set( "g_bWet", true );
		material.Set( "g_tRoofs", roofs );
		material.Set( "g_vRoofArea", area );
	}
}

/// <summary>
/// The materials of a level loaded piece by piece: shared among its pieces, and gone with the last that uses them.
/// </summary>
internal sealed class MaterialScope
{
	readonly Dictionary<string, WeakReference<Material>> materials = new();
	readonly Dictionary<string, WeakReference<Texture>> textures = new();
	readonly System.Runtime.CompilerServices.ConditionalWeakTable<Material, List<Texture>> of = new();

	/// <summary>A material's textures live as long as it does, so that others find them.</summary>
	public void Hold( Material material, List<Texture> its ) => of.AddOrUpdate( material, its );

	public Material Find( string key )
	{
		lock ( materials ) return materials.TryGetValue( key, out var known ) && known.TryGetTarget( out var material ) && material.IsValid() ? material : null;
	}

	public void Keep( string key, Material material )
	{
		lock ( materials ) materials[key] = new( material );
	}

	public Texture FindTexture( string key )
	{
		lock ( textures ) return textures.TryGetValue( key, out var known ) && known.TryGetTarget( out var texture ) && texture.IsValid() ? texture : null;
	}

	public void Keep( string key, Texture texture )
	{
		lock ( textures ) textures[key] = new( texture );
	}
}

/// <summary>
/// Materials for prop surfaces, made from the mount's own shader (Assets/shaders/fox.shader), which reads the game's
/// colour ("_bsm"), normal ("_nrm") and specular ("_srm") textures as they are stored. One material per distinct look,
/// shared by every model that uses it. A texture the game doesn't have, or that fails to load, is replaced by a neutral
/// stand-in (white, flat, mid-rough non-metal) so the surface still draws.
/// <para>
/// The mesh's render flags pick the shader's features: cut-out ("F_ALPHA_TEST"), alpha blended ("F_TRANSLUCENT"),
/// additive ("F_ADDITIVE"), two-sided ("F_RENDER_BACKFACES"), and unlit for the game's "constant" shaders.
/// </para>
/// <para>
/// What a surface reflects, and whether it is metal, comes from the game's table (<see cref="FoxMount.Shines"/>).
/// </para>
/// <para>
/// Layered materials ("F_LAYERED") also get the paint layer, its mask and the layer's UV transform; see
/// <see cref="PropSurface"/>. A material with a layer but no mask slot takes the layer everywhere (D-Dog's and the
/// prisoners' skin techniques have none); a layer or mask the game lacks, or one meant for the second UV set, which
/// the mount doesn't stream yet, leaves the base colour as it is.
/// </para>
/// </summary>
internal sealed class PropMaterials( FoxMount mount )
{
	const string Shader = "shaders/fox.shader", WaterShader = "shaders/fox_water.shader";

	readonly Dictionary<string, Material> materials = new();
	readonly System.Runtime.CompilerServices.ConditionalWeakTable<RainOnMap, Dictionary<string, Material>> ofRain = new();
	readonly Dictionary<string, Texture> direct = new();
	static readonly Dictionary<string, Texture> flats = new();
	int made;

	/// <summary>The textures a surface has, found but not loaded, and what tells its material from others.</summary>
	sealed class Found
	{
		public FtexSource Color, Normal, Specular, Layer, LayerMask, Iris, Lens, Reflection, ShineMap;
		public bool Layered;
		public string Key;

		/// <summary>The material table's entry for each quarter of <see cref="ShineMap"/>'s range (<see cref="PropSurface.Shine"/>).</summary>
		public int[] Shines;

		public IEnumerable<FtexSource> All => new[] { Color, Normal, Specular, Layered ? Layer : null, Layered ? LayerMask : null, Iris, Lens, Reflection, ShineMap }.Where( s => s is not null );
	}

	/// <summary>On a worker: the textures a surface's material will want, none when the level has that material.</summary>
	public IEnumerable<FtexSource> Wanted( PropSurface surface, PackageInfo package, Vector4 sway, MaterialScope scope )
	{
		var found = Find( surface, package, new(), sway );
		return scope?.Find( found.Key ) is not null ? Array.Empty<FtexSource>() : found.All.Where( s => scope?.FindTexture( s.Key ) is null );
	}

	Found Find( PropSurface surface, PackageInfo package, List<string> problems, Vector4 sway )
	{
		var library = mount.Textures;
		var color = surface.Override( "Base_Tex_SRGB" ) ?? library.Find( surface.Color, package );
		var normal = surface.Override( "NormalMap_Tex_NRM" ) ?? library.Find( surface.Normal, package );
		var specular = surface.Override( "SpecularMap_Tex_LIN" ) ?? library.Find( surface.Specular, package );
		if ( surface.Color is not null && color is null ) problems.Add( $"colour texture {Describe( surface.Color )} not found" );
		if ( surface.Normal is not null && normal is null ) problems.Add( $"normal map {Describe( surface.Normal )} not found" );
		if ( surface.Specular is not null && specular is null ) problems.Add( $"specular map {Describe( surface.Specular )} not found" );

		// The layer: off unless its colour is found and the mask (when the material has one) is too
		FtexSource layer = null, layerMask = null;
		bool layered = surface.LayerMode != PropLayerMode.None && surface.Layer is not null;
		if ( layered )
		{
			layer = surface.Override( "Layer_Tex_SRGB" ) ?? library.Find( surface.Layer, package );
			layerMask = surface.Override( "LayerMask_Tex_LIN" ) ?? library.Find( surface.LayerMask, package );
			if ( layer is null ) problems.Add( $"layer texture {Describe( surface.Layer )} not found" );
			if ( surface.LayerMask is not null && layerMask is null ) problems.Add( $"layer mask {Describe( surface.LayerMask )} not found" );
			layered = layer is not null && ( surface.LayerMask is null || layerMask is not null );
		}
		// An eye: the iris over the eyeball's placeholder disc, where the cornea's height map is (see PropSurface.Eye)
		FtexSource iris = null, lens = null, reflection = null;
		if ( surface.Eye )
		{
			iris = surface.Override( "Base_Tex2_SRGB" ) ?? library.Find( surface.Iris, package );
			lens = surface.Override( "LensHeight_Tex_LIN" ) ?? library.Find( surface.Lens, package );
			if ( iris is null || lens is null ) iris = lens = null;
			reflection = surface.Override( "ViewReflection_Tex_LIN" ) ?? library.Find( surface.Reflection, package );
		}
		// Several entries of the material table, and the map that says where each goes; without it, the first everywhere
		var shines = new[] { surface.Shine( 0 ), surface.Shine( 1 ), surface.Shine( 2 ), surface.Shine( 3 ) };
		FtexSource shineMap = null;
		if ( shines.Any( s => s != shines[0] ) )
		{
			shineMap = surface.Override( "MatParamMap_Tex_LIN" ) ?? library.Find( surface.ShineMap, package );
			if ( surface.ShineMap is not null && shineMap is null ) problems.Add( $"material map {Describe( surface.ShineMap )} not found" );
			if ( shineMap is null ) Array.Fill( shines, shines[0] );
		}
		var uv = surface.LayerUv;
		var layerKey = layered ? $"{layer.Key}|{layerMask?.Key}|{(int)surface.LayerMode}|{uv.X}|{uv.Y}|{uv.Z}|{uv.W}|{surface.LayerOnSecondUv}|{surface.MaskOnSecondUv}|{surface.MaskInBlue}" : "";

		var key = $"{color?.Key}|{normal?.Key}|{specular?.Key}|{(int)surface.Blend}|{surface.TwoSided}|{surface.Unlit}|{surface.Emissive}|{surface.SelfColor}|{layerKey}|{surface.Eye}|{iris?.Key}|{lens?.Key}|{reflection?.Key}|{surface.LensScale}|{string.Join( ",", shines )}|{shineMap?.Key}|{sway}|{surface.Water}";
		// A level's own stay with the level: its loader holds what draws with them
		return new Found { Color = color, Normal = normal, Specular = specular, Layer = layer, LayerMask = layerMask, Iris = iris, Lens = lens, Reflection = reflection, ShineMap = shineMap, Shines = shines, Layered = layered, Key = key };
	}

	public Material Get( PropSurface surface, PackageInfo package, List<string> problems, RainOnMap rain = null, Vector4 sway = default, MaterialScope scope = null )
	{
		var found = Find( surface, package, problems, sway );
		var (color, normal, specular, layer, layerMask, iris, lens) = (found.Color, found.Normal, found.Specular, found.Layer, found.LayerMask, found.Iris, found.Lens);
		bool layered = found.Layered;
		var uv = surface.LayerUv;
		var key = found.Key;
		if ( scope?.Find( key ) is { } shared ) return shared;
		var its = new List<Texture>();
		Texture Load( FtexSource source, List<string> problems ) => this.Load( source, problems, scope, its );
		var materials = rain is null ? this.materials : ofRain.GetOrCreateValue( rain );
		if ( scope is null )
			lock ( materials )
			{
				if ( materials.TryGetValue( key, out var cached ) ) return cached;
			}

		var material = Material.Create( $"foxengine/{mount.Ident}/material{System.Threading.Interlocked.Increment( ref made )}", surface.Water > 0 ? WaterShader : Shader );
		if ( surface.Water > 0 )
		{
			material.Set( "g_flShore", surface.Water * FmdlCoordinates.Scale );
			material.Set( "g_flMurk", 1.2f * FmdlCoordinates.Scale );
			material.Set( "g_bHasAlpha", surface.Shader == "tpp_3dfw_PrimRiverModel" );
		}
		material.SetFeature( "F_ALPHA_TEST", surface.Blend == PropBlend.AlphaTest ? 1 : 0 );
		material.SetFeature( "F_TRANSLUCENT", surface.Blend == PropBlend.Translucent ? 1 : 0 );
		material.SetFeature( "F_ADDITIVE", surface.Blend == PropBlend.Additive ? 1 : 0 );
		material.SetFeature( "F_RENDER_BACKFACES", surface.TwoSided ? 1 : 0 );
		material.SetFeature( "F_LAYERED", layered ? 1 : 0 );
		// The mesh streams its second uv set for these (PropBatch / CharacterBatch Uvs2)
		material.SetFeature( "F_SECONDARY_UV", layered && surface.LayerNeedsSecondUv ? 1 : 0 );
		material.SetFeature( "F_SWAY", sway != default ? 1 : 0 );
		material.Set( "g_vSwayShape", sway );
		material.Set( "g_bLayerOnUv2", layered && surface.LayerOnSecondUv );
		material.Set( "g_bMaskOnUv2", layered && surface.MaskOnSecondUv );
		material.Set( "g_bMaskInBlue", layered && surface.MaskInBlue );
		material.Set( "g_bUnlit", surface.Unlit );
		material.Set( "g_bEmissive", surface.Emissive );
		material.Set( "g_vSelfColor", new Vector4( surface.SelfColor.X, surface.SelfColor.Y, surface.SelfColor.Z, surface.SelfColor.W ) );
		material.Set( "g_tColor", Load( color, problems ) ?? Texture.White );
		// x in alpha, y in green: 128 in both is a flat surface
		material.Set( "g_tNormal", Load( normal, problems ) ?? Flat( "normal", new Color32( 128, 128, 128, 128 ) ) );
		// No specular map: some shine, fairly rough
		material.Set( "g_tSpecular", Load( specular, problems ) ?? Flat( "specular", new Color32( 128, 170, 0, 255 ) ) );
		// No layer: white over a black mask leaves the base as it is in either mode
		var layerTexture = layered ? Load( layer, problems ) : null;
		var maskTexture = layered && layerMask is not null ? Load( layerMask, problems ) : null;
		if ( layered && ( layerTexture is null || ( layerMask is not null && maskTexture is null ) ) ) layerTexture = maskTexture = null;
		material.Set( "g_tLayer", layerTexture ?? Texture.White );
		material.Set( "g_tLayerMask", maskTexture ?? ( layerTexture is not null ? Texture.White : Flat( "black", new Color32( 0, 0, 0, 255 ) ) ) );
		material.Set( "g_vLayerUv", new Vector4( uv.X, uv.Y, uv.Z, uv.W ) );
		material.Set( "g_flLayerBlend", surface.LayerMode == PropLayerMode.Blend ? 1f : 0f );
		material.Set( "g_bEye", surface.Eye );
		material.Set( "g_bHasIris", iris is not null );
		material.Set( "g_tIris", ( iris is not null ? Load( iris, problems ) : null ) ?? Texture.White );
		material.Set( "g_tLensHeight", ( lens is not null ? Load( lens, problems ) : null ) ?? Flat( "black", new Color32( 0, 0, 0, 255 ) ) );
		material.Set( "g_flLensScale", surface.LensScale );
		material.Set( "g_tReflection", ( found.Reflection is not null ? Load( found.Reflection, problems ) : null ) ?? Flat( "black", new Color32( 0, 0, 0, 255 ) ) );
		var shineMap = found.ShineMap is not null ? Load( found.ShineMap, problems ) : null;
		material.Set( "g_bManyShines", shineMap is not null );
		material.Set( "g_tShineMap", shineMap ?? Flat( "black", new Color32( 0, 0, 0, 255 ) ) );
		for ( int i = 0; i < 4; i++ )
		{
			var shine = mount.Shines?[found.Shines[i]] ?? MaterialTable.Plain;
			material.Set( $"g_vShine{i}", new Vector4( shine.X, shine.Y, shine.Z, shine.W ) );
		}
		material.Set( "g_flNormalGreen", -1f );
		material.Set( "g_flAlphaTestReference", 0.5f );
		if ( rain is null ) material.Set( "g_bWet", false );
		else rain.Set( material );
		if ( scope is not null )
		{
			scope.Keep( key, material );
			scope.Hold( material, its );
			return material;
		}

		lock ( materials )
		{
			if ( materials.TryGetValue( key, out var raced ) ) return raced;
			materials[key] = material;
		}
		return material;
	}

	/// <summary>
	/// The material of a decal or a road. One of its own every time: those made earlier are drawn earlier, so a level asks
	/// for them in the order they lie on each other.
	/// </summary>
	public Material Decal( FtexSource color, FtexSource normal, FtexSource specular, List<string> problems, RainOnMap rain, MaterialScope scope = null )
	{
		var its = new List<Texture>();
		Texture Load( FtexSource source, List<string> problems ) => this.Load( source, problems, scope, its );
		var material = Material.Create( $"foxengine/{mount.Ident}/decal{System.Threading.Interlocked.Increment( ref made ):d6}", "shaders/fox_decal.shader" );
		material.SetFeature( "F_TRANSLUCENT", 1 );
		material.Set( "g_tColor", Load( color, problems ) ?? Texture.Transparent );
		material.Set( "g_tNormal", Load( normal, problems ) ?? Flat( "normal", new Color32( 128, 128, 128, 128 ) ) );
		material.Set( "g_tSpecular", Load( specular, problems ) ?? Flat( "specular", new Color32( 128, 170, 0, 255 ) ) );
		if ( rain is null ) material.Set( "g_bWet", false );
		else rain.Set( material );
		scope?.Hold( material, its );
		return material;
	}

	/// <summary>
	/// A texture through its registered resource (so models and the asset browser share one copy), or made here for
	/// textures that only exist inside a .pftxs bundle. Null when it can't be loaded (the reason goes into problems).
	/// </summary>
	Texture Load( FtexSource source, List<string> problems, MaterialScope scope, List<Texture> its )
	{
		if ( source is null ) return null;
		if ( scope?.FindTexture( source.Key ) is { } shared )
		{
			its.Add( shared );
			return shared;
		}
		// Those with a loader are kept for good: too many in a level that is walked through piece by piece
		if ( scope is null && mount.TextureLoaderFor( source ) is { } loader )
		{
			var texture = Texture.Load( loader.Path );
			if ( texture is { IsValid: true, IsError: false } ) return texture;
			problems.Add( $"texture {loader.Path} failed to load" );
			return null;
		}

		if ( scope is null )
			lock ( direct )
			{
				if ( direct.TryGetValue( source.Key, out var cached ) ) return cached;
			}
		try
		{
			var texture = mount.CreateTexture( source );
			if ( scope is not null )
			{
				if ( texture is null ) return null;
				scope.Keep( source.Key, texture );
				its.Add( texture );
			}
			else lock ( direct ) direct[source.Key] = texture;
			return texture;
		}
		catch ( Exception e )
		{
			problems.Add( $"texture {source} from {source.Origin} failed: {e.Message}" );
			return null;
		}
	}

	static string Describe( FmdlTexture texture ) => texture.FtexPath ?? ( texture.PathHash != 0 ? texture.PathHash.ToString( "x16" ) : texture.FileName );

	/// <summary>A one-pixel texture of one colour, shared.</summary>
	internal static Texture Flat( string name, Color32 colour )
	{
		lock ( flats )
		{
			if ( flats.TryGetValue( name, out var texture ) ) return texture;
			texture = Texture.Create( 1, 1 ).WithName( $"foxengine_{name}" ).WithData( new[] { colour } ).Finish();
			flats[name] = texture;
			return texture;
		}
	}

	public void Clear()
	{
		lock ( materials ) materials.Clear();
		lock ( direct ) direct.Clear();
	}
}
