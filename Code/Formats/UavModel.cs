using System;
using System.Collections.Generic;
using System.IO;

namespace FoxEngine.Formats
{
	// Inside the namespace: under s&box a file-level using loses to Sandbox's global Vector3
	using System.Numerics;

	/// <summary>One hit volume of the UAV, from the game's .tgt files (Fox space: centre on its bone, full size, metres).</summary>
	public sealed class UavHitVolume
	{
		public string Name, Bone;
		public Vector3 Centre, Size;

		/// <summary>"ring", "head", "camera" or "gun": how hard a hit there counts (<see cref="UavModel"/>).</summary>
		public string Part;

		/// <summary>The weapon choices (<see cref="UavModel.Weapons"/>) that carry it; null for every choice.</summary>
		public int[] Weapons;
	}

	/// <summary>
	/// The Phantom Pain's enemy UAV (stage 3e) as one skinned model: the 15 bones and 9 meshes of
	/// <see cref="ModelPath"/>, its idle (<see cref="MotionPath"/>: the rotor spinning, a gentle hover bob, the legs
	/// settling) and the game's other pieces of it, written down here because the game keeps them in C++ or in files the
	/// mount doesn't otherwise read.
	/// <list type="bullet">
	/// <item>Weapons. The model holds both guns and their bracket in mesh groups none of which is hidden, and no variation
	/// switches them: the game picks the weapon in its C++ from the develop level its Lua sends (TppEneFova.GetUavSetting).
	/// Here they are a body group, "weapon" (<see cref="Weapons"/>): the machine gun (the bracket and the light machine gun,
	/// the default), the grenade launcher (the bracket and the drum launcher) or none. The body (MESH_ROOT) is always drawn.</item>
	/// <item>Colours. Five .fv2 swap the body's and the weapons' textures (<see cref="Colours"/>); the model's default
	/// (uav0_v00, light) is built in and the other four are material groups.</item>
	/// <item>Legs. The two side legs are modelled as copies of the front one, pointing forward; the idle's constant
	/// 120 degree turns on SKL_020_ARM_L and SKL_030_ARM_R swing them into place. Those turns are folded into the model
	/// (<see cref="FoldRestTurns"/>), so the bind pose (a prop, the wreck) stands on three legs too and the baked idle
	/// moves exactly as the game's.</item>
	/// <item>The idle has no .frig: its units are named by the StrCode32 of the bone each turns (plus the root motion's),
	/// each a rotation relative to the parent and, for the root, a position offset from its bind place. <see cref="RigFor"/>
	/// writes that rig down so <see cref="MotionDecoder"/> can decode it like any other clip.</item>
	/// </list>
	/// Engine-neutral; <c>UavLoader</c> turns the result into an s&amp;box model and the verify tool's UavProbe checks it.
	/// </summary>
	public static class UavModel
	{
		public const string ModelPath = "/Assets/tpp/mecha/uav/Scenes/uav0_main0_def.fmdl";
		public const string ConnectPointsPath = "/Assets/tpp/mecha/uav/Scenes/uav0_main0_def.fcnp";
		public const string MotionPath = "/Assets/tpp/motion/mtar/uav/Uav_layers.mtar";
		const string VariationFolder = "/Assets/tpp/fova/mecha/uav/";

		/// <summary>The idle's role (the only clip the UAV has).</summary>
		public const string Idle = "idle";

		/// <summary>The bones, which the model stores by hash only (each checked against its hash by UavProbe).</summary>
		public const string Root = "SKL_000_ROOT", Head = "SKL_001_HEAD", GunBase = "SKL_002_GUNBASE", GunEnd = "SKL_003_GUNBASE_END",
			Camera = "SKL_004_CAMERA", Rotor = "SKL_005_ROTER";

		static readonly string[] KnownBones =
		{
			Root, Head, GunBase, GunEnd, Camera, Rotor,
			"SKL_010_ARM_M", "SKL_011_ARM_M_END", "SKL_020_ARM_L", "SKL_021_ARM_L_END", "SKL_030_ARM_R", "SKL_031_ARM_R_END",
		};

		/// <summary>The weapon body group's name.</summary>
		public const string WeaponGroup = "weapon";

		/// <summary>Weapon choices, in order (choice 0 is the default): label and the mesh groups drawn besides the body.</summary>
		public static readonly (string Label, string[] MeshGroups)[] Weapons =
		{
			("machine gun", new[] { "MESH_arm", "MESH_lmg" }),
			("grenade launcher", new[] { "MESH_arm", "MESH_grenade" }),
			("unarmed", new string[0]),
		};

		public const int MachineGun = 0, GrenadeLauncher = 1, Unarmed = 2;

		/// <summary>The colour variations other than the built-in default (uav0_v00): material group name and .fv2.</summary>
		public static readonly (string Name, string Variation)[] Colours =
		{
			("light, yellow (uav0_v01)", "uav0_v01.fv2"),
			("dark (uav1_v00)", "uav1_v00.fv2"),
			("dark, yellow (uav1_v01)", "uav1_v01.fv2"),
			("dark, blue (uav1_v02)", "uav1_v02.fv2"),
		};

		/// <summary>
		/// The hit volumes of UavDefense.tgt, UavDefenseLmg.tgt and UavDefenseGl.tgt (GeoxTargetDesc boxes, category
		/// "POWER"). Root0 has no offset in the file: it sits on the rotor plane, round the duct ring.
		/// </summary>
		public static readonly UavHitVolume[] HitVolumes =
		{
			new UavHitVolume { Name = "Root0", Bone = Root, Centre = Vector3.Zero, Size = new Vector3( 1.27f, 0.39f, 1.21f ), Part = "ring" },
			new UavHitVolume { Name = "Head", Bone = Head, Centre = new Vector3( -0.005f, -0.08f, -0.016f ), Size = new Vector3( 0.24f, 0.31f, 0.27f ), Part = "head" },
			new UavHitVolume { Name = "Camera", Bone = Camera, Centre = Vector3.Zero, Size = new Vector3( 0.22f, 0.21f, 0.22f ), Part = "camera" },
			new UavHitVolume { Name = "Gun_Rifle", Bone = GunEnd, Centre = new Vector3( -0.057f, 0.003f, 0.19f ), Size = new Vector3( 0.20f, 0.10f, 1.14f ), Part = "gun", Weapons = new[] { MachineGun } },
			new UavHitVolume { Name = "Gun_Launcher0", Bone = GunEnd, Centre = new Vector3( -0.31f, 0.06f, 0.12f ), Size = new Vector3( 0.46f, 0.29f, 0.61f ), Part = "gun", Weapons = new[] { GrenadeLauncher } },
		};

		/// <summary>The connection points the UAV fires and sees from (.fcnp), as stored there in case the file can't be read.</summary>
		public const string LmgMuzzle = "CNP_LMG_MUZZLE_FRASH", GrenadeMuzzle = "CNP_GRENADE_MUZZLE_FRASH", Eye = "CNP_EYE", Light = "CNP_LIGHT";

		static readonly Dictionary<string, (string Bone, Vector3 Offset)> StoredPoints = new Dictionary<string, (string, Vector3)>
		{
			[LmgMuzzle] = (GunEnd, new Vector3( -0.066f, 0.016f, 0.8295519f )),
			[GrenadeMuzzle] = (GunEnd, new Vector3( -0.1462317f, 0.0981929f, 0.6413129f )),
			[Eye] = (Camera, Vector3.Zero),
			[Light] = (Camera, new Vector3( 0.1331044f, -0.0263614f, 0.120940804f )),
		};

		/// <summary>True for the UAV's model path: its static prop is hidden, the built model listed instead.</summary>
		public static bool IsModel( string path ) => string.Equals( path, ModelPath, StringComparison.OrdinalIgnoreCase );

		/// <summary>True for the UAV's motion archive.</summary>
		public static bool IsMotion( string path ) => string.Equals( path, MotionPath, StringComparison.OrdinalIgnoreCase );

		/// <summary>
		/// Builds the UAV: geometry with its body group, material groups and connection points, the idle decoded and folded
		/// with the legs (<see cref="FoldRestTurns"/>), stood on its origin. <paramref name="read"/> reads a game file by path
		/// (packages, then archives; null when missing). Never throws for missing data: what went wrong is in
		/// <see cref="UavBuild.Problems"/>, and without a model the geometry comes back empty.
		/// </summary>
		public static UavBuild Build( PackageIndex packages, FormVariationLibrary variations, FmdlNames names, Func<string, byte[]> read )
		{
			var build = new UavBuild();
			var geometry = build.Geometry;
			geometry.Recipe = new CharacterRecipe { Id = "characters/machines/uav0_main0_def", Title = "UAV", Group = "Machines", Source = ModelPath };
			geometry.Recipe.Models.Add( ModelPath );
			if ( packages == null || !packages.TryGet( ModelPath, out var file ) )
			{
				build.Problems.Add( $"{ModelPath} not found" );
				return build;
			}
			FmdlFile model;
			try
			{
				model = FmdlFile.Read( packages.ReadMemory( file ).Span, names ?? FmdlNames.CreateDefault() );
			}
			catch ( Exception e ) when ( e is InvalidDataException || e is IOException || e is ArgumentException || e is IndexOutOfRangeException )
			{
				build.Problems.Add( $"{ModelPath} couldn't be read: {e.Message}" );
				return build;
			}
			build.Model = model;
			geometry.Pieces.Add( new CharacterPiece { Path = file.Path, File = file, Model = model, AddedBy = "recipe", BoneMap = new int[model.Bones.Count] } );

			AddBones( geometry, model );
			var own = variations?.FindDefault( ModelPath, model, file.Package );
			AddMeshes( geometry, model, file.Package, own, build.Problems );
			if ( variations != null ) AddColours( geometry, model, file.Package, variations, build.Problems );
			ReadPoints( build, read );

			try
			{
				var data = read?.Invoke( MotionPath );
				if ( data == null ) build.Problems.Add( $"{MotionPath} not found; the UAV stands still" );
				else
				{
					var mtar = MtarFile.Read( data );
					if ( mtar.Entries.Count == 0 ) build.Problems.Add( $"{MotionPath} holds no clip" );
					else
					{
						var gani = mtar.ReadClip( 0 );
						var clip = MotionDecoder.Decode( gani, RigFor( gani ), geometry, MotionPath + "#uav0_s_idl", new MotionDecodeOptions(), build.Report );
						if ( clip == null ) build.Problems.Add( "the idle drives none of the UAV's bones" );
						else
						{
							clip.Name = Idle;
							clip.Looping = true;
							build.Idle = clip;
						}
					}
				}
			}
			catch ( Exception e ) when ( e is InvalidDataException || e is ArgumentException || e is IndexOutOfRangeException || e is KeyNotFoundException )
			{
				build.Problems.Add( $"the idle couldn't be decoded: {e.Message}" );
			}

			build.Folded = FoldRestTurns( geometry, build.Idle );
			Measure( geometry );
			geometry.StandOnOrigin();
			Solids( geometry );
			return build;
		}

		/// <summary>The skeleton as stored (positions only, every bind rotation the identity), named from <see cref="KnownBones"/>.</summary>
		static void AddBones( CharacterGeometry geometry, FmdlFile model )
		{
			var byHash = new Dictionary<ulong, string>();
			foreach ( var name in KnownBones ) byHash[FmdlNames.Hash( name ) & 0xFFFFFFFFFFFFUL] = name;
			var piece = geometry.Pieces[0];
			for ( int b = 0; b < model.Bones.Count; b++ )
			{
				var bone = model.Bones[b];
				var fox = new Vector3( bone.WorldPosition.X, bone.WorldPosition.Y, bone.WorldPosition.Z );
				string name = bone.Name;
				if ( string.IsNullOrEmpty( name ) && !byHash.TryGetValue( bone.NameHash & 0xFFFFFFFFFFFFUL, out name ) ) name = "SKL_" + bone.NameHash.ToString( "x12" );
				geometry.AddBone( new CharacterBone { Name = name, NameHash = bone.NameHash, Parent = bone.Parent, FoxPosition = fox, Position = FmdlCoordinates.Position( fox ) } );
				piece.BoneMap[b] = b;
			}
			geometry.BaseBones = model.Bones.Count;
		}

		/// <summary>The weapon choices (indices into <see cref="Weapons"/>) drawing a mesh group; null for the always-drawn body.</summary>
		static List<int> ChoicesOf( FmdlFile model, int group )
		{
			// The top-level group under the root, by name (the file stores the hashes only)
			while ( group >= 0 && group < model.MeshGroups.Count && model.MeshGroups[group].Parent >= 0 && model.MeshGroups[model.MeshGroups[group].Parent].Parent >= 0 )
				group = model.MeshGroups[group].Parent;
			if ( group < 0 || group >= model.MeshGroups.Count ) return null;
			ulong hash = model.MeshGroups[group].NameHash & 0xFFFFFFFFFFFFUL;
			List<int> choices = null;
			for ( int c = 0; c < Weapons.Length; c++ )
				foreach ( var name in Weapons[c].MeshGroups )
					if ( ( FmdlNames.Hash( name ) & 0xFFFFFFFFFFFFUL ) == hash ) ( choices ??= new List<int>() ).Add( c );
			return choices;
		}

		/// <summary>Every drawn mesh as a skinned batch, one per surface and weapon choice set, the default variation's textures on.</summary>
		static void AddMeshes( CharacterGeometry geometry, FmdlFile model, PackageInfo package, FovaDefault own, List<string> problems )
		{
			var weapon = new CharacterBodyGroup { Name = WeaponGroup };
			for ( int c = 0; c < Weapons.Length; c++ ) weapon.Choices.Add( (Weapons[c].Label, 0, c) );
			geometry.BodyGroups.Add( weapon );
			if ( own != null ) geometry.Pieces[0].Variations.Add( $"default {Path.GetFileName( own.Variation.Path )} ({own.Rule})" );

			var batches = new Dictionary<string, CharacterBatch>();
			foreach ( var mesh in model.Meshes )
			{
				bool usable = mesh.Positions != null && mesh.Indices != null && mesh.Indices.Length >= 3 && !mesh.Has( FmdlMeshFlags.ShadowOnly );
				if ( !usable ) { geometry.Pieces[0].HiddenMeshes++; continue; }
				var choices = ChoicesOf( model, mesh.MeshGroup );
				var surface = PropSurface.Of( model, mesh );
				if ( own != null )
				{
					surface.ApplyShine( own );
					foreach ( var swap in own.Textures )
					{
						if ( swap.Source == null || swap.Role == null || swap.Material != surface.Material ) continue;
						if ( surface.Overrides == null ) surface.Overrides = new Dictionary<string, FtexSource>();
						surface.Overrides[swap.Role] = swap.Source;
					}
				}
				string key = surface.Key + ( choices == null ? "" : "|" + string.Join( ",", choices ) );
				if ( !batches.TryGetValue( key, out var batch ) )
				{
					batch = new CharacterBatch { Piece = 0, Package = package, BodyGroup = choices == null ? -1 : 0 };
					if ( choices != null ) batch.Choices.AddRange( choices );
					batch.Mesh.Surface = surface;
					batches.Add( key, batch );
					geometry.Batches.Add( batch );
				}
				AddMesh( model, mesh, batch );
				if ( batch.DrawnByDefault ) geometry.Pieces[0].DrawnMeshes++;
				else geometry.Pieces[0].SwitchableMeshes++;
			}
			foreach ( var batch in geometry.Batches ) if ( batch.BodyGroup == 0 ) weapon.Batches++;
		}

		/// <summary>One mesh's vertices in s&amp;box space, its triangles and its four strongest influences per vertex.</summary>
		static void AddMesh( FmdlFile model, FmdlMesh mesh, CharacterBatch batch )
		{
			var target = batch.Mesh;
			var surface = target.Surface;
			int first = target.Positions.Count;
			int count = mesh.Positions.Length;
			var uvs = mesh.Uvs[0];
			var uvs2 = surface.LayerNeedsSecondUv ? mesh.Uvs[1] : null;
			for ( int i = 0; i < count; i++ )
			{
				target.Positions.Add( FmdlCoordinates.Position( mesh.Positions[i] ) );
				var normal = mesh.Normals != null && i < mesh.Normals.Length ? FmdlCoordinates.Direction( mesh.Normals[i] ) : Vector3.UnitZ;
				float length = normal.Length();
				target.Normals.Add( length > 1e-6f ? normal / length : Vector3.UnitZ );
				target.Uvs.Add( uvs != null && i < uvs.Length ? uvs[i] : Vector2.Zero );
				if ( surface.LayerNeedsSecondUv ) target.Uvs2.Add( uvs2 != null && i < uvs2.Length ? uvs2[i] : Vector2.Zero );
				Pack( mesh, i, model.Bones.Count, batch.Bones, batch.Weights );
			}
			var triangles = FmdlCoordinates.Triangles( mesh.Indices );
			int firstIndex = target.Indices.Count;
			foreach ( int index in triangles )
			{
				if ( index < 0 || index >= count ) throw new InvalidDataException( $"{ModelPath} mesh {mesh.Index} index {index} is outside its {count} vertices" );
				target.Indices.Add( first + index );
			}
			CharacterTangents.Add( target, first, firstIndex );
		}

		/// <summary>A vertex's first four influences (the UAV is rigid: no vertex has more), normalised, strongest first.</summary>
		static void Pack( FmdlMesh mesh, int vertex, int boneCount, List<int> bones, List<float> weights )
		{
			var influences = new List<(int Bone, float Weight)>( 4 );
			for ( int k = 0; k < 4 && mesh.BoneIndices != null && mesh.BoneWeights != null; k++ )
			{
				int at = vertex * 4 + k;
				if ( at >= mesh.BoneIndices.Length || at >= mesh.BoneWeights.Length ) break;
				float weight = mesh.BoneWeights[at];
				int bone = mesh.BoneIndices[at];
				if ( !( weight > 0 ) || bone >= boneCount ) continue;
				int same = influences.FindIndex( x => x.Bone == bone );
				if ( same >= 0 ) influences[same] = (bone, influences[same].Weight + weight);
				else influences.Add( (bone, weight) );
			}
			if ( influences.Count == 0 ) influences.Add( (0, 1f) );
			influences.Sort( ( a, b ) => b.Weight.CompareTo( a.Weight ) );
			float sum = 0;
			foreach ( var influence in influences ) sum += influence.Weight;
			for ( int k = 0; k < 4; k++ )
			{
				bones.Add( k < influences.Count ? influences[k].Bone : 0 );
				weights.Add( k < influences.Count ? influences[k].Weight / sum : 0 );
			}
		}

		/// <summary>The other colour variations as material groups, each swapping the batches' textures by material.</summary>
		static void AddColours( CharacterGeometry geometry, FmdlFile model, PackageInfo package, FormVariationLibrary variations, List<string> problems )
		{
			foreach ( var (name, variation) in Colours )
			{
				var described = variations.Describe( VariationFolder + variation, model, package );
				if ( described == null ) { problems.Add( $"colour {VariationFolder}{variation} not found" ); continue; }
				var group = new CharacterMaterialGroup { Name = name };
				foreach ( var texture in described.Textures )
				{
					if ( texture.Source == null || texture.Role == null ) continue;
					for ( int b = 0; b < geometry.Batches.Count; b++ )
						if ( geometry.Batches[b].Mesh.Surface.Material == texture.Material ) group.Swaps.Add( (b, texture.Role, texture.Source) );
				}
				if ( group.Swaps.Count > 0 ) geometry.MaterialGroups.Add( group );
			}
		}

		/// <summary>The connection points from the .fcnp, else as written in <see cref="StoredPoints"/>.</summary>
		static void ReadPoints( UavBuild build, Func<string, byte[]> read )
		{
			foreach ( var pair in StoredPoints ) build.Points[pair.Key] = pair.Value;
			try
			{
				var data = read?.Invoke( ConnectPointsPath );
				if ( data == null ) { build.Problems.Add( $"{ConnectPointsPath} not found; using the stored connection points" ); return; }
				foreach ( var point in ConnectPointFile.Read( data ).Points )
					if ( point.Name != null && point.Parent != null ) build.Points[point.Name] = (point.Parent, point.Translation);
			}
			catch ( Exception e ) when ( e is InvalidDataException || e is ArgumentException || e is IndexOutOfRangeException )
			{
				build.Problems.Add( $"{ConnectPointsPath} couldn't be read ({e.Message}); using the stored connection points" );
			}
		}

		/// <summary>
		/// The rig the idle is written for, which the game has no .frig of: every unit named by a bone's StrCode32 turns that
		/// bone relative to its parent (and, with a vector, moves it from its bind place: the root's hover bob); the unit
		/// named by no bone is the root motion. Segment ids are the clip's own.
		/// </summary>
		public static FoxRig RigFor( GaniClip clip )
		{
			var rig = new FoxRig();
			int segments = 0;
			foreach ( var unit in clip.Units )
			{
				if ( unit.Layout.Segments.Count == 0 ) continue;
				int first = int.MaxValue;
				bool vector = false, rootMotion = false;
				foreach ( var segment in unit.Layout.Segments )
				{
					first = Math.Min( first, segment.Id );
					vector |= segment.Type == GaniSegmentType.Vector3;
					rootMotion |= segment.Type == GaniSegmentType.QuaternionDiff || segment.Type == GaniSegmentType.VectorDiff;
				}
				var rigUnit = new RigUnit
				{
					Index = rig.Units.Count,
					Type = rootMotion ? RigUnitType.Root : vector ? RigUnitType.LocalTransform : RigUnitType.LocalOrientation,
					TrackCount = unit.Layout.Segments.Count,
					FirstSegment = first,
				};
				if ( !rootMotion )
				{
					rigUnit.Bones = new[] { rig.Bones.Count };
					rig.Bones.Add( new RigBone { Unit = rigUnit.Index, NameHash = unit.NameHash } );
				}
				rig.Units.Add( rigUnit );
				segments += unit.Layout.Segments.Count;
			}
			rig.SegmentCount = segments;
			return rig;
		}

		/// <summary>
		/// Folds into the model each bone the clip holds at one constant turn away from its bind (the side legs' 120 degrees):
		/// the bone's descendants' bind places and every vertex they carry turn about the bone by it, the bone's track loses
		/// it, and its descendants' tracks are turned into the new frame (a rotation q becomes R q R⁻¹, a position p becomes
		/// R p), so every frame skins exactly as before. Returns the names of the bones folded.
		/// </summary>
		public static List<string> FoldRestTurns( CharacterGeometry geometry, AnimationClip clip )
		{
			var folded = new List<string>();
			if ( clip == null ) return folded;
			for ( int b = 0; b < geometry.Bones.Count; b++ )
			{
				var bone = geometry.Bones[b];
				if ( bone.Parent < 0 || !clip.Tracks.TryGetValue( bone.NameHash, out var track ) || track.Rotations is not { Length: > 0 } rotations ) continue;
				var rest = Quaternion.Normalize( rotations[0] );
				bool constant = true;
				foreach ( var q in rotations ) constant &= Math.Abs( Quaternion.Dot( Quaternion.Normalize( q ), rest ) ) > 0.99999f;
				float angle = 2f * MathF.Acos( Math.Min( 1f, Math.Abs( rest.W ) ) ) * 180f / MathF.PI;
				if ( !constant || angle < 1f ) continue;

				var subtree = new HashSet<int> { b };
				for ( int d = b + 1; d < geometry.Bones.Count; d++ ) if ( subtree.Contains( geometry.Bones[d].Parent ) ) subtree.Add( d );
				var inverse = Quaternion.Inverse( rest );
				var pivot = bone.FoxPosition;

				// The bone's own track loses the turn; its descendants' turn into its new frame
				for ( int f = 0; f < rotations.Length; f++ ) rotations[f] = Quaternion.Normalize( rotations[f] * inverse );
				foreach ( int d in subtree )
				{
					if ( d == b ) continue;
					var child = geometry.Bones[d];
					child.FoxPosition = pivot + Vector3.Transform( child.FoxPosition - pivot, rest );
					child.Position = FmdlCoordinates.Position( child.FoxPosition );
					if ( !clip.Tracks.TryGetValue( child.NameHash, out var childTrack ) ) continue;
					if ( childTrack.Rotations != null )
						for ( int f = 0; f < childTrack.Rotations.Length; f++ ) childTrack.Rotations[f] = Quaternion.Normalize( rest * childTrack.Rotations[f] * inverse );
					if ( childTrack.Positions != null )
						for ( int f = 0; f < childTrack.Positions.Length; f++ ) childTrack.Positions[f] = Vector3.Transform( childTrack.Positions[f], rest );
				}

				// The skin they carry turns about the bone (in s&box space)
				var turn = AnimationSpace.Rotation( rest );
				var centre = bone.Position;
				foreach ( var batch in geometry.Batches )
				{
					var mesh = batch.Mesh;
					for ( int v = 0; v < mesh.Positions.Count; v++ )
					{
						float carried = 0;
						for ( int k = 0; k < 4; k++ ) if ( subtree.Contains( batch.Bones[v * 4 + k] ) ) carried += batch.Weights[v * 4 + k];
						if ( carried < 0.5f ) continue;
						mesh.Positions[v] = centre + Vector3.Transform( mesh.Positions[v] - centre, turn );
						mesh.Normals[v] = Vector3.Transform( mesh.Normals[v], turn );
						var t = mesh.Tangents[v];
						var along = Vector3.Transform( new Vector3( t.X, t.Y, t.Z ), turn );
						mesh.Tangents[v] = new Vector4( along, t.W );
					}
				}
				folded.Add( bone.Name );
			}
			return folded;
		}

		/// <summary>The box round everything the default weapon draws.</summary>
		static void Measure( CharacterGeometry geometry )
		{
			var min = new Vector3( float.MaxValue );
			var max = new Vector3( float.MinValue );
			foreach ( var batch in geometry.Batches )
			{
				if ( !batch.DrawnByDefault ) continue;
				foreach ( var p in batch.Mesh.Positions )
				{
					min = Vector3.Min( min, p );
					max = Vector3.Max( max, p );
				}
			}
			geometry.Min = min.X <= max.X ? min : Vector3.Zero;
			geometry.Max = min.X <= max.X ? max : Vector3.Zero;
		}

		/// <summary>Every solid triangle the default weapon draws, for the model's collision and traces.</summary>
		static void Solids( CharacterGeometry geometry )
		{
			geometry.SolidPoints.Clear();
			geometry.SolidIndices.Clear();
			foreach ( var batch in geometry.Batches )
			{
				if ( !batch.DrawnByDefault || !batch.Mesh.Surface.Solid ) continue;
				int first = geometry.SolidPoints.Count;
				geometry.SolidPoints.AddRange( batch.Mesh.Positions );
				foreach ( int index in batch.Mesh.Indices ) geometry.SolidIndices.Add( first + index );
			}
		}
	}

	/// <summary>What <see cref="UavModel.Build"/> made.</summary>
	public sealed class UavBuild
	{
		public readonly CharacterGeometry Geometry = new CharacterGeometry();

		/// <summary>The model as read (null when it couldn't be).</summary>
		public FmdlFile Model;

		/// <summary>The idle ("idle"), decoded and folded with the legs; null when it couldn't be.</summary>
		public AnimationClip Idle;

		/// <summary>What decoding the idle did.</summary>
		public readonly MotionDecodeReport Report = new MotionDecodeReport();

		/// <summary>Bones whose constant turn was folded into the model (<see cref="UavModel.FoldRestTurns"/>).</summary>
		public List<string> Folded = new List<string>();

		/// <summary>Connection points by name: the bone each hangs on and its offset there (Fox space, metres).</summary>
		public readonly Dictionary<string, (string Bone, Vector3 Offset)> Points = new Dictionary<string, (string, Vector3)>();

		public readonly List<string> Problems = new List<string>();
	}
}
