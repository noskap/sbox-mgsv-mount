using System;
using System.Collections.Generic;
using System.IO;

namespace FoxEngine.Formats
{
	using System.Numerics;

	/// <summary>One model hung at a connection point of a built character: what asks for it, where it goes, and whether it was added.</summary>
	public sealed class CharacterAttachment
	{
		/// <summary>The attached .fmdl's game path; null when the variation's hash names no model in the packages.</summary>
		public string Model;

		/// <summary>The connection point's name ("CNP_EYE"), or "CNP_" plus its StrCode32 in hex when no file names it.</summary>
		public string ConnectPoint;

		/// <summary>StrCode32 of <see cref="ConnectPoint"/>.</summary>
		public uint ConnectPointHash;

		/// <summary>What asks for it: "parts &lt;.parts path&gt; (&lt;partName&gt;)", "code &lt;.parts path&gt; (&lt;partName&gt;)" or "variation &lt;.fv2 path&gt;".</summary>
		public string Source;

		/// <summary>The .fcnp the point was found in; null when none had it.</summary>
		public string PointFile;

		/// <summary>The bone the connection point names as its parent ("SKL_004_HEAD").</summary>
		public string ParentBone;

		/// <summary>Index into <see cref="CharacterGeometry.Bones"/> of the bone the model rides on (all its weight); -1 when unplaced.</summary>
		public int Bone = -1;

		/// <summary>
		/// The connection point in the character's Fox space (metres, Y up, base model frame, not raised by
		/// <see cref="CharacterGeometry.GroundOffset"/>): where the attached model's origin goes, and how it is turned.
		/// </summary>
		public Vector3 FoxPosition;
		public Quaternion Rotation = Quaternion.Identity;

		/// <summary>The same point in s&amp;box space (inches, Z up), raised like the rest of the character.</summary>
		public Vector3 Position;

		/// <summary>Offset of the point from <see cref="Bone"/>, in Fox metres (the .fcnp's translation, plus any steps between).</summary>
		public Vector3 Offset;

		/// <summary>Index into <see cref="CharacterGeometry.Pieces"/> once added; -1 when only found, or left out.</summary>
		public int Piece = -1;

		/// <summary>Why it can't be placed or drawn; null when it can.</summary>
		public string Problem;

		/// <summary>Meshes and triangles added (0 until <see cref="CharacterAttachments.Attach"/>).</summary>
		public int Meshes, Triangles;

		/// <summary>Mesh group names the .parts hides on the attached model ("invisibleMeshNames"); null when none.</summary>
		public List<string> HiddenGroups;

		public override string ToString()
			=> $"{SoldierTables.Stem( Model ?? "?" )} at {ConnectPoint} on {ParentBone ?? "?"} {Offset} ({Source})" + ( Problem != null ? ": " + Problem : "" );
	}

	/// <summary>
	/// The models a character hangs at connection points ("CNP_..."): Miller's sunglasses at CNP_EYE, a prisoner's
	/// handcuffs, items in a hand. <see cref="CharacterBuilder"/> joins models bound to bones; these are the rest. They are
	/// named in two places:
	/// <list type="bullet">
	/// <item>a .parts file's ConnectModelDescriptions: a model, the part it depends on ("Body") and its
	/// "connectPointNames" ({ CNP_EYE: "" }, the key is the point on that part);</item>
	/// <item>a form variation's connection-point attachments (StrCode32 of the point, PathCode64 of the model), for the
	/// variations the builder applied (fixed changes plus the chosen option of each choice);</item>
	/// <item>whole .parts the game joins in code (<see cref="CodeConnected"/>: the Gecko's gatling and missile pod).</item>
	/// </list>
	/// Each point is read from the .fcnp of the part it belongs to (<see cref="ConnectPointFile"/>): a parent bone and an
	/// offset and turn from it. Fox models carry no bind rotations, so a bone's frame is the model's frame moved to the
	/// bone, and the point's frame is that moved by the offset and turned by the rotation. The attached model is drawn in
	/// that frame, rigid: every vertex is weighted 100% to the parent bone, so the ragdoll (and later animation) carries it.
	/// Engine-neutral. Thread-safe once built, like the builder.
	/// </summary>
	public sealed class CharacterAttachments
	{
		readonly PackageIndex packages;
		readonly FormVariationLibrary variations;
		readonly FmdlNames names;
		readonly FoxDataNames partsNames;
		readonly object gate = new object();
		Dictionary<ulong, PackagedFile> modelsByHash;
		Dictionary<string, PackagedFile> pointFilesByStem;
		Dictionary<string, string> pointFilesByModel;
		readonly Dictionary<string, ConnectPointFile> pointFiles = new Dictionary<string, ConnectPointFile>( StringComparer.OrdinalIgnoreCase );
		readonly Dictionary<string, PartsFile> partsFiles = new Dictionary<string, PartsFile>( StringComparer.OrdinalIgnoreCase );

		/// <summary>
		/// Whole .parts the game hangs on a body in code, by the body's .parts: each one's main model at a point of the body.
		/// No data file joins them; the game's C++ does (the Gecko's object, SsdSPEnemy, names only its own .parts). The
		/// Gecko wears its gatling on the right arm and its 4-tube missile pod on the left; the same package also has a
		/// poison-gas launcher for each arm (gec0_rgas0, gec0_lgas0), which aren't hung: the mount has no gas attack. The
		/// weapons' models are drawn in the frame of the point, as their own .fcnp muzzle points are measured
		/// (<see cref="MuzzlePoint"/>).
		/// </summary>
		static readonly Dictionary<string, (string Parts, string Point)[]> CodeConnected = new Dictionary<string, (string, string)[]>( StringComparer.OrdinalIgnoreCase )
		{
			["/Assets/ssd/parts/mecha/gec/gec0_main0_def_v00.parts"] = new[]
			{
				( "/Assets/ssd/parts/mecha/gec/gec0_rgun0_def_v00.parts", "CNP_WP_R" ),
				( "/Assets/ssd/parts/mecha/gec/gec0_ltwo0_def_v00.parts", "CNP_WP_L" ),
			},
		};

		/// <param name="packages">Where models, .parts and .fcnp files are read from.</param>
		/// <param name="variations">The game's form variations (for the attached models' own default textures, and the
		/// recipe's attachments when the caller doesn't pass the applied variations); null for Ground Zeroes.</param>
		/// <param name="names">Material and role names models are read with; may be null.</param>
		/// <param name="partsNames">Names for the hashed strings of Ground Zeroes' .parts (see <see cref="FoxDataNames.AddKnownPaths"/>); may be null.</param>
		public CharacterAttachments( PackageIndex packages, FormVariationLibrary variations, FmdlNames names, FoxDataNames partsNames = null )
		{
			this.packages = packages ?? throw new ArgumentNullException( nameof( packages ) );
			this.variations = variations;
			this.names = names ?? FmdlNames.CreateDefault();
			this.partsNames = partsNames;
		}

		/// <summary>
		/// The .parts file a recipe was made from (the catalogue starts <see cref="CharacterRecipe.Source"/> with its path),
		/// or null for table recipes and hand-written ones.
		/// </summary>
		public static string PartsPathOf( CharacterRecipe recipe )
		{
			string source = recipe?.Source;
			if ( string.IsNullOrEmpty( source ) ) return null;
			int end = source.IndexOf( "; ", StringComparison.Ordinal );
			string first = end >= 0 ? source.Substring( 0, end ) : source;
			return first.EndsWith( ".parts", StringComparison.OrdinalIgnoreCase ) ? first : null;
		}

		/// <summary>
		/// What would be attached to a built character, placed on its skeleton, without changing it. The geometry may be
		/// taken before or after <see cref="CharacterGeometry.StandOnOrigin"/> and before or after bone pruning.
		/// </summary>
		/// <param name="geometry">The built character (bones, pieces with their bone maps).</param>
		/// <param name="applied">The variation descriptions the builder applied, any piece, in order (duplicates are fine);
		/// null to describe the recipe's variations against the body here, plus each piece's default the way the builder
		/// picks it.</param>
		/// <param name="partsPath">The recipe's .parts file; null takes it from <see cref="PartsPathOf"/>.</param>
		public List<CharacterAttachment> Find( CharacterGeometry geometry, IEnumerable<FovaDefault> applied = null, string partsPath = null )
		{
			if ( geometry == null ) throw new ArgumentNullException( nameof( geometry ) );
			var found = new List<CharacterAttachment>();
			if ( geometry.Pieces.Count == 0 || geometry.Bones.Count == 0 ) return found;
			var seen = new HashSet<string>( StringComparer.OrdinalIgnoreCase );
			var parts = ReadParts( partsPath ?? PartsPathOf( geometry.Recipe ) );

			// The .parts file's connected models, at the points of the part they depend on
			if ( parts != null )
				foreach ( var model in parts.Models )
				{
					if ( model.Kind != "ConnectModelDescription" ) continue;
					var points = ConnectPointNames( model );
					if ( model.ModelFile == null )
					{
						found.Add( new CharacterAttachment { ConnectPoint = points.Count > 0 ? points[0] : "?", Source = $"parts {parts.Path} ({model.PartName})",
							Problem = model.UnnamedModelHash != 0 ? $"model 0x{model.UnnamedModelHash:x} has no known path" : "no model set" } );
						continue;
					}
					string onModel = DependedModel( parts, model );
					if ( points.Count == 0 )
					{
						found.Add( new CharacterAttachment { Model = model.ModelFile, ConnectPoint = "?", Source = $"parts {parts.Path} ({model.PartName})", Problem = "no connection point named" } );
						continue;
					}
					// One model, one point: the first is where it hangs (no file seen names more)
					string point = points[0];
					if ( !seen.Add( model.ModelFile + "@" + point ) ) continue;
					var attachment = new CharacterAttachment
					{
						Model = model.ModelFile,
						ConnectPoint = point,
						ConnectPointHash = ConnectPointFile.StrCode32( point ),
						Source = $"parts {parts.Path} ({model.PartName ?? model.Entity?.Name})",
					};
					Place( geometry, attachment, onModel, parts, model.InvisibleMeshNames );
					found.Add( attachment );
				}

			// Whole .parts the game hangs on this body in code
			if ( parts != null && CodeConnected.TryGetValue( parts.Path, out var connected ) )
				foreach ( var (weaponPath, point) in connected )
				{
					var weapon = ReadParts( weaponPath );
					var body = weapon?.MainModel;
					var attachment = new CharacterAttachment
					{
						Model = body?.ModelFile,
						ConnectPoint = point,
						ConnectPointHash = ConnectPointFile.StrCode32( point ),
						Source = $"code {weaponPath} ({body?.PartName ?? "?"})",
					};
					if ( body?.ModelFile == null ) attachment.Problem = $"{weaponPath} names no model";
					else if ( !seen.Add( body.ModelFile + "@" + point ) ) continue;
					else Place( geometry, attachment, parts.MainModel?.ModelFile, parts, body.InvisibleMeshNames.Count > 0 ? body.InvisibleMeshNames : null );
					found.Add( attachment );
				}

			// The variations' connection-point attachments
			foreach ( var variation in applied ?? Applied( geometry ) )
			{
				if ( variation == null ) continue;
				foreach ( var item in variation.Attachments )
				{
					if ( item.ConnectPoint == 0 || item.Model == 0 ) continue;
					var file = ModelByHash( item.Model );
					string key = ( file?.Path ?? item.Model.ToString( "x16" ) ) + "@" + item.ConnectPoint.ToString( "x8" );
					if ( !seen.Add( key ) ) continue;
					var attachment = new CharacterAttachment
					{
						Model = file?.Path,
						ConnectPoint = "CNP_" + item.ConnectPoint.ToString( "x8" ),
						ConnectPointHash = item.ConnectPoint,
						Source = "variation " + variation.Variation.Path,
					};
					if ( file == null ) attachment.Problem = $"model {item.Model:x16} isn't in the packages";
					else Place( geometry, attachment, geometry.Pieces[0].Path, parts, null );
					found.Add( attachment );
				}
			}
			return found;
		}

		/// <summary>
		/// Finds the attachments (<see cref="Find"/>) and adds each placeable one to the character: a new piece (bone map
		/// all on its bone) and its drawn meshes as batches, every vertex weighted 100% to the connection point's bone,
		/// with solid triangles, bounds and the model's own default variation (textures, mesh groups) as the builder gives
		/// its pieces. Call it in <see cref="CharacterBuilder.Build"/> after the pieces' meshes and before pruning (the
		/// carrying bones then count as used), or on a finished character: it then follows the raise already applied, and
		/// stands the character on its origin again if an attachment reaches below the feet. Problems also go to
		/// <see cref="CharacterGeometry.Problems"/>.
		/// </summary>
		public List<CharacterAttachment> Attach( CharacterGeometry geometry, IEnumerable<FovaDefault> applied = null, string partsPath = null )
		{
			var found = Find( geometry, applied, partsPath );
			bool stood = geometry.GroundOffset != 0;
			foreach ( var attachment in found )
			{
				if ( attachment.Problem == null && attachment.Bone >= 0 ) AddModel( geometry, attachment );
				if ( attachment.Problem != null ) geometry.Problems.Add( $"attachment {SoldierTables.Stem( attachment.Model ?? "?" )} at {attachment.ConnectPoint}: {attachment.Problem}" );
			}
			if ( stood && geometry.Min.Z < -0.01f ) geometry.StandOnOrigin();
			return found;
		}

		/// <summary>The variations the builder applies when the caller doesn't say: the recipe's, described on the body, plus each untargeted piece's default.</summary>
		List<FovaDefault> Applied( CharacterGeometry geometry )
		{
			var list = new List<FovaDefault>();
			if ( variations == null ) return list;
			var recipe = geometry.Recipe;
			foreach ( var piece in geometry.Pieces )
			{
				if ( piece.Model == null || piece.File == null || piece.AddedBy == null || piece.AddedBy.StartsWith( "attachment", StringComparison.Ordinal ) ) continue;
				bool dressed = false;
				if ( recipe != null )
					foreach ( var path in recipe.Variations )
					{
						var described = variations.Describe( path, piece.Model, piece.File.Package );
						if ( described == null ) continue;
						dressed |= Targets( piece.Model, described );
						if ( piece == geometry.Pieces[0] ) list.Add( described );
					}
				if ( !dressed && variations.FindDefault( piece.Path, piece.Model, piece.File.Package ) is { } own ) list.Add( own );
			}
			return list;
		}

		/// <summary>True when a variation swaps a texture of the model's materials or switches one of its mesh groups (the builder's rule).</summary>
		static bool Targets( FmdlFile model, FovaDefault variation )
		{
			if ( variation.Textures.Count > 0 ) return true;
			foreach ( var group in model.MeshGroups )
			{
				uint code = (uint)group.NameHash;
				if ( variation.HideMeshGroups.Contains( code ) || variation.ShowMeshGroups.Contains( code ) ) return true;
			}
			return false;
		}

		/// <summary>The keys of a connected model's "connectPointNames" map (the points on the part it depends on).</summary>
		static List<string> ConnectPointNames( PartsModel model )
		{
			var list = new List<string>();
			var points = model.Entity?.Get( "connectPointNames" );
			if ( points?.Keys != null )
				foreach ( var key in points.Keys )
					if ( !string.IsNullOrEmpty( key.Text ) ) list.Add( key.Text );
			return list;
		}

		/// <summary>The model of the part a connected model depends on (normally the body), or the main model.</summary>
		static string DependedModel( PartsFile parts, PartsModel model )
		{
			var depends = model.Entity?.Get( "depends" );
			if ( depends != null )
				foreach ( var value in depends.Values )
					if ( value is FoxDataEntityLink link && link.Handle != 0 && model.Entity.DataSet.TryGetEntity( link.Handle, out var other ) )
						foreach ( var candidate in parts.Models )
							if ( candidate.Entity == other && candidate.ModelFile != null ) return candidate.ModelFile;
			return parts.MainModel?.ModelFile;
		}

		/// <summary>
		/// Finds the attachment's connection point (on <paramref name="onModel"/>'s .fcnp first, then every other piece's) and
		/// its bone in the merged skeleton, and fills in where it goes; sets <see cref="CharacterAttachment.Problem"/> when
		/// it can't be placed.
		/// </summary>
		void Place( CharacterGeometry geometry, CharacterAttachment attachment, string onModel, PartsFile parts, List<string> hidden )
		{
			if ( attachment.Model == null || !packages.TryGet( attachment.Model, out _ ) )
			{
				attachment.Problem = $"model {attachment.Model} not found";
				return;
			}

			// The point: on the part it belongs to, else on any piece (all share the merged bones)
			var candidates = new List<string>();
			if ( onModel != null ) candidates.Add( onModel );
			foreach ( var piece in geometry.Pieces )
				if ( piece.Path != null && !candidates.Exists( c => string.Equals( c, piece.Path, StringComparison.OrdinalIgnoreCase ) ) ) candidates.Add( piece.Path );
			ConnectPoint point = null;
			ConnectPointFile file = null;
			foreach ( var model in candidates )
			{
				string path = PointFileOf( model, parts );
				var read = path != null ? ReadPointFile( path ) : null;
				var found = read?.Find( attachment.ConnectPointHash );
				if ( found == null ) continue;
				point = found;
				file = read;
				attachment.PointFile = path;
				break;
			}
			if ( point == null )
			{
				attachment.Problem = "connection point not found in any piece's .fcnp";
				return;
			}
			attachment.ConnectPoint = point.Name;

			// Walk up through points named as parents (none seen, but allowed) to a bone
			var offset = Vector3.Zero;
			var rotation = Quaternion.Identity;
			var at = point;
			int bone = -1;
			for ( int depth = 0; at != null && depth < 16; depth++ )
			{
				// This point's frame inside its parent's: offset, then turn
				offset = at.Translation + Vector3.Transform( offset, at.Rotation );
				rotation = Quaternion.Normalize( at.Rotation * rotation );
				attachment.ParentBone = at.Parent ?? "SKL_" + at.ParentHash.ToString( "x8" );
				if ( at.ParentHash == 0 ) { bone = 0; break; }
				bone = BoneByCode( geometry, at.ParentHash, ref offset );
				if ( bone >= 0 ) break;
				var next = file.Find( at.ParentHash );
				at = next != null && next != at ? next : null;
			}
			if ( bone < 0 )
			{
				attachment.Problem = $"bone {attachment.ParentBone} isn't in the skeleton";
				return;
			}

			var carrier = geometry.Bones[bone];
			attachment.Bone = bone;
			attachment.Offset = offset;
			attachment.Rotation = rotation;
			attachment.FoxPosition = carrier.FoxPosition + offset;
			attachment.Position = carrier.Position + FmdlCoordinates.Position( offset );
			attachment.HiddenGroups = hidden;
		}

		/// <summary>
		/// The merged bone whose StrCode32 is <paramref name="code"/>. A bone the skeleton lacks (pruned, or only in a piece's
		/// own model) is looked up in the pieces' models: the offset grows by its distance from the nearest ancestor the
		/// skeleton has, which then carries it. -1 when no piece has it.
		/// </summary>
		static int BoneByCode( CharacterGeometry geometry, uint code, ref Vector3 offset )
		{
			for ( int b = 0; b < geometry.Bones.Count; b++ )
				if ( (uint)geometry.Bones[b].NameHash == code ) return b;
			foreach ( var piece in geometry.Pieces )
			{
				var bones = piece.Model?.Bones;
				if ( bones == null || piece.BoneMap == null ) continue;
				for ( int b = 0; b < bones.Count; b++ )
				{
					if ( (uint)bones[b].NameHash != code ) continue;
					for ( int up = bones[b].Parent, depth = 0; up >= 0 && up < bones.Count && depth < 256; up = bones[up].Parent, depth++ )
					{
						if ( up >= piece.BoneMap.Length || piece.BoneMap[up] < 0 ) continue;
						offset += Fox( bones[b].WorldPosition ) - Fox( bones[up].WorldPosition );
						return piece.BoneMap[up];
					}
				}
			}
			return -1;
		}

		/// <summary>Reads the attached model and adds its drawn meshes as one rigid piece riding on the attachment's bone.</summary>
		void AddModel( CharacterGeometry geometry, CharacterAttachment attachment )
		{
			if ( !packages.TryGet( attachment.Model, out var file ) )
			{
				attachment.Problem = "model not found";
				return;
			}
			FmdlFile model;
			try
			{
				model = FmdlFile.Read( packages.ReadMemory( file ).Span, names );
			}
			catch ( Exception e ) when ( e is InvalidDataException || e is IOException || e is ArgumentException || e is IndexOutOfRangeException )
			{
				attachment.Problem = "model couldn't be read: " + e.Message;
				return;
			}

			int p = geometry.Pieces.Count;
			var piece = new CharacterPiece { Path = file.Path, File = file, Model = model, AddedBy = "attachment at " + attachment.ConnectPoint + " (" + attachment.Source + ")" };
			piece.BoneMap = new int[model.Bones.Count];
			for ( int b = 0; b < piece.BoneMap.Length; b++ ) piece.BoneMap[b] = attachment.Bone;

			// Mesh groups: the model's own flags, its default variation, then the part's hidden mesh names
			var visible = new bool[model.MeshGroups.Count];
			for ( int g = 0; g < visible.Length; g++ ) visible[g] = !model.MeshGroups[g].Invisible;
			var own = variations?.FindDefault( file.Path, model, file.Package );
			if ( own != null )
			{
				Switch( model, visible, own.HideMeshGroups, false );
				Switch( model, visible, own.ShowMeshGroups, true );
				piece.Variations.Add( $"default {Path.GetFileName( own.Variation.Path )} ({own.Rule})" );
			}
			if ( attachment.HiddenGroups != null )
				foreach ( var name in attachment.HiddenGroups )
					Switch( model, visible, new List<uint> { ConnectPointFile.StrCode32( name ) }, false );
			piece.GroupVisible = visible;

			var lift = geometry.Bones[attachment.Bone].Position - FmdlCoordinates.Position( geometry.Bones[attachment.Bone].FoxPosition );
			var origin = attachment.FoxPosition;
			var batches = new Dictionary<string, CharacterBatch>();
			var min = geometry.IsEmpty ? new Vector3( float.MaxValue ) : geometry.Min;
			var max = geometry.IsEmpty ? new Vector3( float.MinValue ) : geometry.Max;
			int firstBatch = geometry.Batches.Count;
			foreach ( var mesh in model.Meshes )
			{
				if ( !Drawn( model, mesh, visible ) || mesh.Positions == null || mesh.Indices == null || mesh.Indices.Length < 3 )
				{
					piece.HiddenMeshes++;
					continue;
				}
				var surface = PropSurface.Of( model, mesh );
				if ( !batches.TryGetValue( surface.Key, out var batch ) )
				{
					batch = new CharacterBatch { Piece = p, Package = file.Package };
					batch.Mesh.Surface = surface;
					batches.Add( surface.Key, batch );
					geometry.Batches.Add( batch );
				}

				var target = batch.Mesh;
				int first = target.Positions.Count, count = mesh.Positions.Length;
				var uvs = mesh.Uvs[0];
				var uvs2 = surface.LayerNeedsSecondUv ? mesh.Uvs[1] : null;
				for ( int i = 0; i < count; i++ )
				{
					var fox = origin + Vector3.Transform( mesh.Positions[i] * PointScale, attachment.Rotation );
					var position = FmdlCoordinates.Position( fox ) + lift;
					target.Positions.Add( position );
					var normal = mesh.Normals != null && i < mesh.Normals.Length ? FmdlCoordinates.Direction( Vector3.Transform( mesh.Normals[i], attachment.Rotation ) ) : Vector3.UnitZ;
					float length = normal.Length();
					target.Normals.Add( length > 1e-6f ? normal / length : Vector3.UnitZ );
					target.Uvs.Add( uvs != null && i < uvs.Length ? uvs[i] : Vector2.Zero );
					if ( surface.LayerNeedsSecondUv ) target.Uvs2.Add( uvs2 != null && i < uvs2.Length ? uvs2[i] : Vector2.Zero );
					min = Vector3.Min( min, position );
					max = Vector3.Max( max, position );
					batch.Bones.Add( attachment.Bone ); batch.Bones.Add( 0 ); batch.Bones.Add( 0 ); batch.Bones.Add( 0 );
					batch.Weights.Add( 1 ); batch.Weights.Add( 0 ); batch.Weights.Add( 0 ); batch.Weights.Add( 0 );
				}
				var triangles = FmdlCoordinates.Triangles( mesh.Indices );
				int firstIndex = target.Indices.Count;
				foreach ( int index in triangles )
				{
					if ( index < 0 || index >= count ) throw new InvalidDataException( $"{file.Path} mesh {mesh.Index} index {index} is outside its {count} vertices" );
					target.Indices.Add( first + index );
				}
				CharacterTangents.Add( target, first, firstIndex );
				if ( surface.Solid )
				{
					int pointFirst = geometry.SolidPoints.Count;
					for ( int i = 0; i < count; i++ ) geometry.SolidPoints.Add( target.Positions[first + i] );
					foreach ( int index in triangles ) geometry.SolidIndices.Add( pointFirst + index );
				}
				piece.DrawnMeshes++;
				attachment.Triangles += triangles.Length / 3;
			}
			if ( piece.DrawnMeshes == 0 )
			{
				attachment.Problem = "nothing in the model is drawn by default";
				return;
			}
			geometry.Pieces.Add( piece );
			geometry.Min = min;
			geometry.Max = max;
			attachment.Piece = p;
			attachment.Meshes = piece.DrawnMeshes;

			// The model's default textures, as the builder swaps them
			if ( own != null )
			{
				for ( int b = firstBatch; b < geometry.Batches.Count; b++ ) geometry.Batches[b].Mesh.Surface.ApplyShine( own );
				foreach ( var swap in own.Textures )
				{
					if ( swap.Role == null || swap.Source == null ) continue;
					for ( int b = firstBatch; b < geometry.Batches.Count; b++ )
					{
						var surface = geometry.Batches[b].Mesh.Surface;
						if ( surface.Material != swap.Material ) continue;
						if ( surface.Overrides == null ) surface.Overrides = new Dictionary<string, FtexSource>();
						surface.Overrides[swap.Role] = swap.Source;
						piece.TextureSwaps++;
					}
				}
			}
		}

		/// <summary>Every connection point seen has scale (1, 1, 1); the model is drawn at its own size.</summary>
		const float PointScale = 1f;

		static int Switch( FmdlFile model, bool[] visible, List<uint> codes, bool show )
		{
			int count = 0;
			foreach ( uint code in codes )
				for ( int g = 0; g < model.MeshGroups.Count; g++ )
					if ( (uint)model.MeshGroups[g].NameHash == code )
					{
						visible[g] = show;
						count++;
					}
			return count;
		}

		/// <summary>True when the mesh isn't a shadow proxy and its group and every parent group are visible (the builder's rule).</summary>
		static bool Drawn( FmdlFile model, FmdlMesh mesh, bool[] visible )
		{
			if ( mesh.Has( FmdlMeshFlags.ShadowOnly ) ) return false;
			int group = mesh.MeshGroup;
			for ( int depth = 0; group >= 0 && group < visible.Length && depth < 64; depth++ )
			{
				if ( !visible[group] ) return false;
				group = model.MeshGroups[group].Parent;
			}
			return true;
		}

		/// <summary>
		/// A model's .fcnp: the one its .parts names (when the recipe's .parts describes this model), else the file next to
		/// the model with the same name, else any .fcnp with the model's name, else the one any character .parts pairs with
		/// the model. Null when there is none.
		/// </summary>
		public string PointFileOf( string modelPath, PartsFile parts = null )
		{
			if ( modelPath == null ) return null;
			if ( parts != null )
				foreach ( var model in parts.Models )
					if ( model.ConnectPointFile != null && string.Equals( model.ModelFile, modelPath, StringComparison.OrdinalIgnoreCase ) && packages.TryGet( model.ConnectPointFile, out _ ) )
						return model.ConnectPointFile;
			string beside = Path.ChangeExtension( modelPath, ".fcnp" );
			if ( packages.TryGet( beside, out _ ) ) return beside;
			lock ( gate )
			{
				if ( pointFilesByStem == null )
				{
					pointFilesByStem = new Dictionary<string, PackagedFile>( StringComparer.OrdinalIgnoreCase );
					foreach ( var file in packages.WithExtension( "fcnp" ) )
					{
						string stem = SoldierTables.Stem( file.Path );
						if ( file.Named && stem != null && !pointFilesByStem.ContainsKey( stem ) ) pointFilesByStem.Add( stem, file );
					}
				}
				if ( pointFilesByStem.TryGetValue( SoldierTables.Stem( modelPath ) ?? "", out var byStem ) ) return byStem.Path;
			}
			return PointFileFromAnyParts( modelPath );
		}

		/// <summary>The .fcnp some character .parts pairs with the model (built once: every .parts under /chara/).</summary>
		string PointFileFromAnyParts( string modelPath )
		{
			lock ( gate )
			{
				if ( pointFilesByModel == null )
				{
					pointFilesByModel = new Dictionary<string, string>( StringComparer.OrdinalIgnoreCase );
					foreach ( var file in packages.WithExtension( "parts" ) )
					{
						if ( !file.Named || file.Path.IndexOf( "/chara/", StringComparison.OrdinalIgnoreCase ) < 0 ) continue;
						PartsFile parts;
						try { parts = PartsFile.Read( file.Path, packages.Read( file ), partsNames ); }
						catch ( Exception e ) when ( e is InvalidDataException || e is ArgumentException || e is IndexOutOfRangeException ) { continue; }
						foreach ( var model in parts.Models )
							if ( model.ModelFile != null && model.ConnectPointFile != null && !pointFilesByModel.ContainsKey( model.ModelFile ) && packages.TryGet( model.ConnectPointFile, out _ ) )
								pointFilesByModel.Add( model.ModelFile, model.ConnectPointFile );
					}
				}
				return pointFilesByModel.TryGetValue( modelPath, out var path ) ? path : null;
			}
		}

		/// <summary>A .fcnp by path, read once; null when missing or unreadable.</summary>
		public ConnectPointFile ReadPointFile( string path )
		{
			lock ( gate )
			{
				if ( pointFiles.TryGetValue( path, out var cached ) ) return cached;
				ConnectPointFile result = null;
				if ( packages.TryGet( path, out var file ) )
					try { result = ConnectPointFile.Read( packages.ReadMemory( file ).Span ); }
					catch ( InvalidDataException ) { }
				pointFiles[path] = result;
				return result;
			}
		}

		/// <summary>A .parts by path, read once; null when missing or unreadable.</summary>
		PartsFile ReadParts( string path )
		{
			if ( path == null ) return null;
			lock ( gate )
			{
				if ( partsFiles.TryGetValue( path, out var cached ) ) return cached;
				PartsFile result = null;
				if ( packages.TryGet( path, out var file ) )
					try { result = PartsFile.Read( file.Path, packages.Read( file ), partsNames ); }
					catch ( Exception e ) when ( e is InvalidDataException || e is ArgumentException || e is IndexOutOfRangeException ) { }
				partsFiles[path] = result;
				return result;
			}
		}

		/// <summary>The game path of the model a variation names by PathCode64, or null when the packages lack it.</summary>
		public string ModelPath( ulong hash ) => ModelByHash( hash )?.Path;

		/// <summary>A model by the PathCode64 a variation stores (with or without the extension bits), or null.</summary>
		PackagedFile ModelByHash( ulong hash )
		{
			lock ( gate )
			{
				if ( modelsByHash == null )
				{
					modelsByHash = new Dictionary<ulong, PackagedFile>();
					foreach ( var file in packages.WithExtension( "fmdl" ) )
					{
						if ( !file.Named ) continue;
						ulong key = Hashing.HashFileNameWithExtension( file.Path );
						if ( !modelsByHash.ContainsKey( key ) ) modelsByHash.Add( key, file );
						key &= 0xFFFFFFFFFFFFUL;
						if ( !modelsByHash.ContainsKey( key ) ) modelsByHash.Add( key, file );
					}
				}
				if ( modelsByHash.TryGetValue( hash, out var found ) ) return found;
				return modelsByHash.TryGetValue( hash & 0xFFFFFFFFFFFFUL, out found ) ? found : null;
			}
		}

		static Vector3 Fox( Vector4 v ) => new Vector3( v.X, v.Y, v.Z );
	}
}
