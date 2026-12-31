using System;
using System.Collections.Generic;

namespace FoxEngine.Formats
{
	using System.Numerics;

	/// <summary>How a prop surface mixes with what is behind it, from the mesh's render flags.</summary>
	public enum PropBlend
	{
		/// <summary>Solid.</summary>
		Opaque = 0,

		/// <summary>Cut out where the colour texture's alpha is below one half (fences, foliage cards, decals).</summary>
		AlphaTest = 1,

		/// <summary>Alpha blended (glass, "3ddc" decals).</summary>
		Translucent = 2,

		/// <summary>Added on top (glows).</summary>
		Additive = 3,
	}

	/// <summary>How a material's paint layer ("Layer_Tex_SRGB", where "LayerMask_Tex_LIN" says) goes over its base colour.</summary>
	public enum PropLayerMode
	{
		/// <summary>No layer.</summary>
		None = 0,

		/// <summary>Techniques "..._LayerMul_...": the base colour times the layer, where the mask is set (camouflage, paint).</summary>
		Multiply = 1,

		/// <summary>Techniques "..._LayerBl_..." and "..._LayerSRGBBl_...": the layer instead of the base colour, where the mask is set.</summary>
		Blend = 2,
	}

	/// <summary>
	/// How one mesh of a model is drawn: which of the model's material instances, its blend mode and the three textures a
	/// prop material uses. Fox Engine keeps blending, cut-out and two-sidedness on the mesh, not the material, so two meshes
	/// with one material can still draw differently.
	/// <para>
	/// Texture roles: "Base_Tex_SRGB" (or "Base_Tex_LIN" on water and some glass) is the colour, alpha the opacity;
	/// "NormalMap_Tex_NRM" the normal map (x in alpha, y in green, which grows up the image); "SpecularMap_Tex_LIN" the
	/// "_srm" map (red specular, green roughness, blue how clearly metal mirrors its surroundings; whether it is metal comes
	/// from <see cref="Shine"/>). Their UV repeat parameters only ever scale secondary maps
	/// (checked on every material in both games), so the main maps use the mesh's first UV set as stored.
	/// </para>
	/// <para>
	/// Layered techniques ("..._LayerMul_...", "..._LayerBl_...", "..._LayerSRGBBl_...") add a paint layer
	/// ("Layer_Tex_SRGB", read at uv * repeat + shift) where the mask ("LayerMask_Tex_LIN", its red channel, or its blue one
	/// in the techniques with two detail normals) and the layer's own alpha say: multiplied into the base colour, or
	/// blended over it. Horse tack, D-Dog's coat and vehicle paint keep their colour there over a
	/// near-white base. The mask's other channels belong to the detail normals. Detail normals ("SubNormal"), runtime dirt
	/// and blood ("Dirty_Tex_LIN") and incidence maps are still left out.
	/// </para>
	/// </summary>
	public sealed class PropSurface
	{
		/// <summary>Index into <see cref="FmdlFile.Materials"/>.</summary>
		public int Material;

		/// <summary>The material's Fox shader name, e.g. "fox_3ddf_basic" (null when the name isn't known).</summary>
		public string Shader;

		/// <summary>The material's technique, e.g. "fox3DDF_Blin_LayerMul_LNM" (null when the name isn't known).</summary>
		public string Technique;

		public PropBlend Blend;

		/// <summary>Drawn from both sides.</summary>
		public bool TwoSided;

		/// <summary>Not lit (the game's "constant" shaders).</summary>
		public bool Unlit;

		/// <summary>
		/// The glow ("constant") techniques, fox3DFW_Constant*: drawn unlit as emission, the texture times
		/// <see cref="SelfColor"/> (rgb colour, w intensity). Survive's kaiju, Wanderer crystals and boss glows; TPP's lamps.
		/// </summary>
		public bool Emissive;

		/// <summary>Water (a level's puddles and swamps): metres of depth over which its edge comes in; 0 for anything else.</summary>
		public float Water;
		public Vector4 SelfColor = Vector4.One;

		/// <summary>The textures, or null when the material has none in that role.</summary>
		public FmdlTexture Color, Normal, Specular;

		/// <summary>The material's paint layer ("Layer_Tex_SRGB") and where it goes ("LayerMask_Tex_LIN"); null when it has none.</summary>
		public FmdlTexture Layer, LayerMask;

		/// <summary>
		/// Textures the game swaps in at runtime (the model's default form variation), by role name ("Base_Tex_SRGB",
		/// "NormalMap_Tex_NRM", "SpecularMap_Tex_LIN", "Layer_Tex_SRGB", "LayerMask_Tex_LIN"); they win over the model's
		/// own. Null when nothing is swapped.
		/// </summary>
		public Dictionary<string, FtexSource> Overrides;

		/// <summary>A copy of this surface (the texture swaps dictionary shared until replaced).</summary>
		public PropSurface Copy() => new PropSurface
		{
			Material = Material, Shader = Shader, Technique = Technique, Blend = Blend, TwoSided = TwoSided, Unlit = Unlit, Emissive = Emissive, SelfColor = SelfColor,
			Color = Color, Normal = Normal, Specular = Specular, Layer = Layer, LayerMask = LayerMask, Overrides = Overrides,
			LayerMode = LayerMode, LayerUv = LayerUv, MaskOnSecondUv = MaskOnSecondUv, LayerOnSecondUv = LayerOnSecondUv,
			Eye = Eye, Iris = Iris, Lens = Lens, Reflection = Reflection, LensScale = LensScale, Water = Water,
			ShineIndices = new[] { ShineIndices[0], ShineIndices[1], ShineIndices[2], ShineIndices[3] }, ShineMap = ShineMap,
		};

		/// <summary>
		/// The material's entries in the game's <see cref="MaterialTable"/> ("MatParamIndex_0" to "_3"), as stored:
		/// <see cref="MaterialTable.Count"/> where there is none. <see cref="Shine"/> says which are used.
		/// </summary>
		public int[] ShineIndices = { MaterialTable.Count, MaterialTable.Count, MaterialTable.Count, MaterialTable.Count };

		/// <summary>Where each of several entries goes ("MatParamMap_Tex_LIN": red, in quarters); null when the material has no map.</summary>
		public FmdlTexture ShineMap;

		/// <summary>
		/// The table entry drawn in a quarter (0 to 3) of <see cref="ShineMap"/>'s range, or <see cref="MaterialTable.Count"/>
		/// for none. The game's "2MT" and "3MT" techniques stop at their second and third entry, so the last one a material
		/// has also covers the quarters after it.
		/// </summary>
		public int Shine( int quarter )
		{
			string technique = Technique ?? "";
			int last = Has( technique, "2MT" ) ? 1 : Has( technique, "3MT" ) ? 2 : 3;
			for ( int i = Math.Min( quarter, last ); i >= 0; i-- )
				if ( ShineIndices[i] >= 0 && ShineIndices[i] < MaterialTable.Count ) return ShineIndices[i];
			return MaterialTable.Count;
		}

		/// <summary>
		/// Takes over the table entries a form variation gives this surface's material: a camouflage can turn metal into paint.
		/// Returns how many were set.
		/// </summary>
		public int ApplyShine( FovaDefault variation )
		{
			int applied = 0;
			foreach ( var (material, role, value) in variation.Parameters )
			{
				int slot = material == Material ? Array.IndexOf( ShineRoles, role ) : -1;
				if ( slot < 0 || !float.IsFinite( value.X ) ) continue;
				ShineIndices[slot] = (int)value.X;
				applied++;
			}
			return applied;
		}

		static readonly string[] ShineRoles = { "MatParamIndex_0", "MatParamIndex_1", "MatParamIndex_2", "MatParamIndex_3" };

		/// <summary>
		/// An eye (the game's "fox_3ddf_eye" shader, "fox3DDF_Eye..." techniques): the base colour is the eyeball with a
		/// flat dark disc where the iris goes; <see cref="Iris"/> ("Base_Tex2_SRGB", which the faces' eye-colour choice
		/// swaps) is drawn over that disc, masked by <see cref="Lens"/> ("LensHeight_Tex_LIN", the cornea's bulge, which
		/// covers exactly the disc) and slid behind it as the view moves. Read as stored, like the game's own shader does.
		/// </summary>
		public bool Eye;

		/// <summary>The eye's iris and cornea height textures (see <see cref="Eye"/>); null otherwise.</summary>
		public FmdlTexture Iris, Lens;

		/// <summary>The reflection painted on an eye ("ViewReflection_Tex_LIN"), looked up by the way it faces the camera; null otherwise.</summary>
		public FmdlTexture Reflection;

		/// <summary>How deep behind the cornea an eye's iris lies ("HeightScale", mostly 0.6).</summary>
		public float LensScale;

		/// <summary>The swapped-in texture for a role, or null.</summary>
		public FtexSource Override( string role )
		{
			FtexSource source;
			return Overrides != null && Overrides.TryGetValue( role, out source ) ? source : null;
		}

		/// <summary>How the layer combines with the base colour (None when the technique has no layer).</summary>
		public PropLayerMode LayerMode;

		/// <summary>
		/// Where the layer is read: uv * (X, Y) + (Z, W), from "URepeat_UV", "VRepeat_UV", "UShift_UV" and "VShift_UV".
		/// The base, normal, specular and mask maps use the mesh's first UV set as stored.
		/// </summary>
		public Vector4 LayerUv = new Vector4( 1, 1, 0, 0 );

		/// <summary>
		/// The technique reads the mask from the mesh's second UV set: "..._MaskUV_...", and "..._NrmUV_..." /
		/// "..._NrmLyMskUV_...", which keep the normal map, layer and mask on a second, unique unwrap while the base colour
		/// tiles on the first (checked against the textures' UV islands on rocks, D-Dog's coat and Mother Base floors).
		/// </summary>
		public bool MaskOnSecondUv;

		/// <summary>
		/// The techniques with two detail normals ("..._2SubNorm_...") keep the layer's place in the mask's blue channel, red
		/// and green being how much of each normal there is; all others have it in red (read from the game's own shaders).
		/// </summary>
		public bool MaskInBlue => Has( Technique ?? "", "2SubNorm" );

		/// <summary>The technique reads the layer from the second UV set ("..._NrmUV_...", "..._NrmLyMskUV_...").</summary>
		public bool LayerOnSecondUv;

		/// <summary>
		/// The layer needs the second UV set, which the mount doesn't stream to the GPU yet: such surfaces are drawn with their
		/// base colour alone (reading the mask on the first set would scatter the layer at random).
		/// </summary>
		public bool LayerNeedsSecondUv => LayerMode != PropLayerMode.None && ( MaskOnSecondUv || LayerOnSecondUv );

		/// <summary>Takes part in collision: solid surfaces and cut-outs, but not two-sided cards (foliage) or anything see-through.</summary>
		public bool Solid => Blend == PropBlend.Opaque || ( Blend == PropBlend.AlphaTest && !TwoSided );

		/// <summary>Meshes with the same key draw the same way and are merged into one batch.</summary>
		public string Key => Material + "|" + (int)Blend + "|" + (TwoSided ? 1 : 0) + "|" + (Unlit ? 1 : 0) + "|" + (Emissive ? SelfColor.ToString() : "");

		/// <summary>Reads how a mesh is drawn.</summary>
		public static PropSurface Of( FmdlFile model, FmdlMesh mesh )
		{
			var material = mesh.Material >= 0 && mesh.Material < model.Materials.Count ? model.Materials[mesh.Material] : null;
			var surface = new PropSurface
			{
				Material = mesh.Material,
				Shader = material?.Shader,
				Technique = material?.Technique,
				TwoSided = mesh.Has( FmdlMeshFlags.TwoSided ),
				Unlit = mesh.Has( FmdlMeshFlags.Unlit ),
			};

			if ( mesh.Has( FmdlMeshFlags.Blend ) ) surface.Blend = mesh.BlendMode == 1 ? PropBlend.Additive : PropBlend.Translucent;
			else if ( mesh.Has( FmdlMeshFlags.AlphaTest ) || mesh.Has( FmdlMeshFlags.HardCutout ) ) surface.Blend = PropBlend.AlphaTest;

			if ( material != null )
			{
				surface.Color = TextureOf( model, material, "Base_Tex_SRGB" ) ?? TextureOf( model, material, "Base_Tex_LIN" );
				surface.Normal = TextureOf( model, material, "NormalMap_Tex_NRM" );
				surface.Specular = TextureOf( model, material, "SpecularMap_Tex_LIN" );
				ReadLayer( model, material, surface );
				if ( ( material.Technique ?? "" ).IndexOf( "_Eye", StringComparison.Ordinal ) >= 0 || ( material.Shader ?? "" ).EndsWith( "_eye", StringComparison.Ordinal ) )
				{
					surface.Eye = true;
					surface.Iris = TextureOf( model, material, "Base_Tex2_SRGB" );
					surface.Lens = TextureOf( model, material, "LensHeight_Tex_LIN" );
					surface.Reflection = TextureOf( model, material, "ViewReflection_Tex_LIN" );
					surface.LensScale = Parameter( material, "HeightScale", 0 );
				}
				for ( int i = 0; i < ShineRoles.Length; i++ ) surface.ShineIndices[i] = (int)Parameter( material, ShineRoles[i], MaterialTable.Count );
				surface.ShineMap = TextureOf( model, material, "MatParamMap_Tex_LIN" );
				ReadGlow( material, surface );
			}
			return surface;
		}

		/// <summary>
		/// Glow techniques: the texture is greyscale and the colour is the material's SelfColor (kaiju blue, boss yellow);
		/// a black SelfColor (lamps the game animates) draws white. The intensity (1 to 50 in the data) is clamped to 1-4
		/// as a starting point for tuning in s&amp;box.
		/// </summary>
		static void ReadGlow( FmdlMaterialInstance material, PropSurface surface )
		{
			string technique = material.Technique ?? "";
			if ( !technique.StartsWith( "fox3DFW_Constant", StringComparison.Ordinal ) && !technique.StartsWith( "tpp3DFW_Constant", StringComparison.Ordinal ) ) return;
			surface.Unlit = true;
			surface.Emissive = true;
			var parameter = material.FindParameter( "SelfColor" );
			var rgb = parameter == null ? Vector3.One : new Vector3( parameter.Value.X, parameter.Value.Y, parameter.Value.Z );
			float sum = rgb.X + rgb.Y + rgb.Z;
			if ( !float.IsFinite( sum ) || sum <= 0.01f ) rgb = Vector3.One;
			float intensity = Parameter( material, "SelfColorIntensityMin", Parameter( material, "SelfColorIntensity", 1 ) );
			surface.SelfColor = new Vector4( rgb, Math.Clamp( intensity, 1f, 4f ) );
		}

		/// <summary>The layer textures and their UV transform, for the layered techniques.</summary>
		static void ReadLayer( FmdlFile model, FmdlMaterialInstance material, PropSurface surface )
		{
			surface.LayerMode = LayerModeOf( material.Technique );
			if ( surface.LayerMode == PropLayerMode.None ) return;
			surface.Layer = TextureOf( model, material, "Layer_Tex_SRGB" );
			surface.LayerMask = TextureOf( model, material, "LayerMask_Tex_LIN" );
			string technique = material.Technique ?? "";
			bool unique = Has( technique, "NrmUV" ) || Has( technique, "NrmLyMskUV" );
			surface.MaskOnSecondUv = unique || Has( technique, "MaskUV" );
			surface.LayerOnSecondUv = unique;
			surface.LayerUv = new Vector4(
				Parameter( material, "URepeat_UV", 1 ), Parameter( material, "VRepeat_UV", 1 ),
				Parameter( material, "UShift_UV", 0 ), Parameter( material, "VShift_UV", 0 ) );
		}

		/// <summary>The layer mode a technique name says ("fox3DDF_Blin_LayerMul_LNM" → Multiply), None for unknown names.</summary>
		public static PropLayerMode LayerModeOf( string technique )
		{
			if ( technique == null ) return PropLayerMode.None;
			if ( technique.IndexOf( "LayerMul", StringComparison.Ordinal ) >= 0 ) return PropLayerMode.Multiply;
			if ( technique.IndexOf( "LayerBl", StringComparison.Ordinal ) >= 0 || technique.IndexOf( "LayerSRGBBl", StringComparison.Ordinal ) >= 0 ) return PropLayerMode.Blend;
			return PropLayerMode.None;
		}

		static bool Has( string text, string part ) => text.IndexOf( part, StringComparison.Ordinal ) >= 0;

		static float Parameter( FmdlMaterialInstance material, string role, float fallback )
		{
			var parameter = material.FindParameter( role );
			float value = parameter == null ? fallback : parameter.Value.X;
			return float.IsFinite( value ) ? value : fallback;
		}

		internal static FmdlTexture TextureOf( FmdlFile model, FmdlMaterialInstance material, string role )
		{
			var slot = material.FindTexture( role );
			return slot != null && slot.Texture >= 0 && slot.Texture < model.Textures.Count ? model.Textures[slot.Texture] : null;
		}
	}

	/// <summary>The vertices and triangles drawn with one <see cref="PropSurface"/>, in s&amp;box space (inches, Z up, counter-clockwise).</summary>
	public sealed class PropBatch
	{
		public PropSurface Surface;
		public readonly List<Vector3> Positions = new List<Vector3>();
		public readonly List<Vector3> Normals = new List<Vector3>();

		/// <summary>Tangent along increasing U; w is +1 when normal × tangent points along increasing V, else -1.</summary>
		public readonly List<Vector4> Tangents = new List<Vector4>();
		public readonly List<Vector2> Uvs = new List<Vector2>();

		/// <summary>
		/// The second UV set (zero where a mesh has none), filled only for surfaces whose layer reads it
		/// (<see cref="PropSurface.LayerNeedsSecondUv"/>), for when the loader streams it.
		/// </summary>
		public readonly List<Vector2> Uvs2 = new List<Vector2>();
		public readonly List<int> Indices = new List<int>();

		/// <summary>
		/// Each vertex's leading bone (the model's bone index, the one weighing most; 0 for an unskinned mesh), when built with
		/// bones (<see cref="PropBuilder.Build(FmdlFile, ICollection{ulong}, bool)"/>); null otherwise.
		/// </summary>
		public List<int> Bones;

		/// <summary>Each vertex's mesh group (index into the model's), alongside <see cref="Bones"/>; null otherwise.</summary>
		public List<int> Groups;

		/// <summary>The part it belongs to (index into <see cref="PropGeometry.Parts"/>), or -1 when it is always drawn.</summary>
		public int Part = -1;
	}

	/// <summary>A mesh group of a prop that can be shown or hidden by itself.</summary>
	public sealed class PropPart
	{
		/// <summary>Index into <see cref="FmdlFile.MeshGroups"/>.</summary>
		public int MeshGroup;

		/// <summary>Its name, unique within the model: the game's where known, else "group_" and its index.</summary>
		public string Name;

		/// <summary>The game shows it by default.</summary>
		public bool Shown;
	}

	/// <summary>A model ready to become an s&amp;box prop: its drawn batches and the solid surface collision is built from.</summary>
	public sealed class PropGeometry
	{
		public readonly List<PropBatch> Batches = new List<PropBatch>();

		/// <summary>The parts that can be shown or hidden (<see cref="PropBuilder.BuildWithParts"/>); empty otherwise.</summary>
		public readonly List<PropPart> Parts = new List<PropPart>();

		/// <summary>Whether the game draws a batch by default.</summary>
		public bool IsShown( PropBatch batch ) => batch.Part < 0 || Parts[batch.Part].Shown;

		/// <summary>Every solid triangle (see <see cref="PropSurface.Solid"/>) as positions and a triangle list.</summary>
		public readonly List<Vector3> SolidPoints = new List<Vector3>();
		public readonly List<int> SolidIndices = new List<int>();

		/// <summary>Box around everything drawn by default (zero when nothing is).</summary>
		public Vector3 Min, Max;

		/// <summary>Meshes drawn, and meshes left out because the game hides them by default (shadow proxies, "_IV" groups).</summary>
		public int DrawnMeshes, HiddenMeshes, BrokenMeshes;

		public int TriangleCount
		{
			get
			{
				int count = 0;
				foreach ( var batch in Batches ) count += batch.Indices.Count / 3;
				return count;
			}
		}
	}

	/// <summary>
	/// Turns an .fmdl into <see cref="PropGeometry"/>: every mesh the game draws by default (<see cref="FmdlFile.IsVisibleByDefault"/>),
	/// at its highest level of detail, converted to s&amp;box space with <see cref="FmdlCoordinates"/>, grouped by how it is
	/// drawn. Tangents are rebuilt from the UVs so their handedness matches what the prop shader expects. Engine-neutral and
	/// thread-safe (no shared state).
	/// </summary>
	public static class PropBuilder
	{
		/// <summary>
		/// Puts the textures a default form variation swaps in onto the surfaces of the materials it names, the way the game
		/// dresses a model at runtime (animal coats, weapon paint). Swaps whose texture can't be found are left out.
		/// The material table entries it sets go with them. Returns how many of both were replaced.
		/// </summary>
		public static int ApplyVariation( PropGeometry geometry, FovaDefault variation )
		{
			if ( variation == null ) return 0;
			int applied = 0;
			foreach ( var batch in geometry.Batches )
			{
				var surface = batch.Surface;
				applied += surface.ApplyShine( variation );
				foreach ( var swap in variation.Textures )
				{
					if ( swap.Material != surface.Material || swap.Source == null || swap.Role == null ) continue;
					if ( surface.Overrides == null ) surface.Overrides = new Dictionary<string, FtexSource>();
					surface.Overrides[swap.Role] = swap.Source;
					applied++;
				}
			}
			return applied;
		}

		public static PropGeometry Build( FmdlFile model ) => Build( model, null );

		/// <summary>The bone weighing most on a vertex (model bone index), 0 when the mesh isn't skinned.</summary>
		static int LeadingBone( FmdlMesh mesh, int vertex )
		{
			if ( mesh.BoneIndices == null || mesh.BoneWeights == null || mesh.BoneIndices.Length < vertex * 4 + 4 || mesh.BoneWeights.Length < vertex * 4 + 4 ) return 0;
			int best = 0;
			for ( int k = 1; k < 4; k++ )
				if ( mesh.BoneWeights[vertex * 4 + k] > mesh.BoneWeights[vertex * 4 + best] ) best = k;
			return mesh.BoneIndices[vertex * 4 + best];
		}

		/// <summary>As <see cref="Build(FmdlFile)"/>, also drawing the hidden mesh groups named in <paramref name="shownGroups"/> (see <see cref="FmdlFile.IsVisible"/>).</summary>
		public static PropGeometry Build( FmdlFile model, ICollection<ulong> shownGroups ) => Build( model, shownGroups, false );

		/// <summary>As <see cref="Build(FmdlFile, ICollection{ulong})"/>; with <paramref name="withBones"/> each batch also keeps its vertices' leading bones (<see cref="PropBatch.Bones"/>).</summary>
		public static PropGeometry Build( FmdlFile model, ICollection<ulong> shownGroups, bool withBones ) => Build( model, shownGroups, withBones, null );

		/// <summary>As <see cref="Build(FmdlFile, ICollection{ulong}, bool)"/>, leaving out the meshes <paramref name="leaveOut"/> picks (counted as hidden).</summary>
		public static PropGeometry Build( FmdlFile model, ICollection<ulong> shownGroups, bool withBones, Predicate<FmdlMesh> leaveOut ) => Build( model, shownGroups, withBones, leaveOut, null );

		/// <summary>
		/// As <see cref="Build(FmdlFile)"/>, with up to <paramref name="most"/> of the model's mesh groups as parts that can be
		/// shown or hidden (<see cref="PropGeometry.Parts"/>), the ones the game hides included. Hidden ones are neither solid nor
		/// in the box. A model with one mesh group, or with nothing shown by default, has no parts.
		/// <paramref name="names"/> has the names of mesh groups The Phantom Pain only stores hashes of.
		/// </summary>
		public static PropGeometry BuildWithParts( FmdlFile model, FmdlNames names, int most ) => Build( model, null, false, null, PartsOf( model, names, most ) );

		static List<PropPart> PartsOf( FmdlFile model, FmdlNames names, int most )
		{
			var shown = new SortedDictionary<int, bool>();
			foreach ( var mesh in model.Meshes )
				if ( mesh.MeshGroup >= 0 && mesh.MeshGroup < model.MeshGroups.Count && !mesh.Has( FmdlMeshFlags.ShadowOnly ) && mesh.Positions != null
					&& mesh.Indices != null && mesh.Indices.Length >= 3 && AllFinite( mesh.Positions ) && !IsNormalOnlyDecal( model, mesh ) )
					shown[mesh.MeshGroup] = model.IsVisible( mesh, null );

			var parts = new List<PropPart>();
			if ( shown.Count < 2 || !shown.ContainsValue( true ) ) return parts;
			// When they don't all fit, the ones the game shows anyway can do without
			foreach ( bool isShown in new[] { false, true } )
				foreach ( var pair in shown )
					if ( pair.Value == isShown && parts.Count < most ) parts.Add( new PropPart { MeshGroup = pair.Key, Shown = isShown } );
			parts.Sort( ( a, b ) => a.MeshGroup.CompareTo( b.MeshGroup ) );

			var taken = new HashSet<string>( StringComparer.OrdinalIgnoreCase );
			foreach ( var part in parts )
			{
				var group = model.MeshGroups[part.MeshGroup];
				string name = group.Name;
				if ( string.IsNullOrEmpty( name ) && ( names == null || !names.TryGet( group.NameHash & 0xffffffffffffUL, out name ) ) ) name = "group_" + part.MeshGroup;
				part.Name = taken.Add( name ) ? name : name + "_" + part.MeshGroup;
				taken.Add( part.Name );
			}
			return parts;
		}

		static PropGeometry Build( FmdlFile model, ICollection<ulong> shownGroups, bool withBones, Predicate<FmdlMesh> leaveOut, List<PropPart> parts )
		{
			var geometry = new PropGeometry();
			if ( parts != null ) geometry.Parts.AddRange( parts );
			var batches = new Dictionary<string, PropBatch>();
			bool any = false;
			var min = new Vector3( float.MaxValue );
			var max = new Vector3( float.MinValue );

			foreach ( var mesh in model.Meshes )
			{
				int part = geometry.Parts.FindIndex( p => p.MeshGroup == mesh.MeshGroup );
				bool shown = model.IsVisible( mesh, shownGroups );
				if ( !shown && ( part < 0 || mesh.Has( FmdlMeshFlags.ShadowOnly ) ) || mesh.Positions == null || mesh.Indices == null || mesh.Indices.Length < 3
					|| leaveOut != null && leaveOut( mesh ) )
				{
					geometry.HiddenMeshes++;
					continue;
				}
				// A few Metal Gear Survive meshes (ssdb_plnt001) hold non-finite positions; such a mesh is left out
				// rather than poisoning the bounds, tangents and collision hull.
				if ( !AllFinite( mesh.Positions ) )
				{
					geometry.BrokenMeshes++;
					continue;
				}
				// Decals that only write normal and specular (Survive's avatar faces: fox3DDC_ with no colour map) would draw
				// as a white film
				if ( IsNormalOnlyDecal( model, mesh ) )
				{
					geometry.HiddenMeshes++;
					continue;
				}

				var surface = PropSurface.Of( model, mesh );
				PropBatch batch;
				string key = part < 0 ? surface.Key : surface.Key + "|part " + part;
				if ( !batches.TryGetValue( key, out batch ) )
				{
					batch = new PropBatch { Surface = surface, Part = part, Bones = withBones ? new List<int>() : null, Groups = withBones ? new List<int>() : null };
					batches.Add( key, batch );
					geometry.Batches.Add( batch );
				}

				int first = batch.Positions.Count;
				int count = mesh.Positions.Length;
				var uvs = mesh.Uvs[0];
				var uvs2 = surface.LayerNeedsSecondUv ? mesh.Uvs[1] : null;
				for ( int i = 0; i < count; i++ )
				{
					var position = FmdlCoordinates.Position( mesh.Positions[i] );
					batch.Positions.Add( position );
					var normal = mesh.Normals != null && i < mesh.Normals.Length ? FmdlCoordinates.Direction( mesh.Normals[i] ) : Vector3.UnitZ;
					float length = normal.Length();
					batch.Normals.Add( length > 1e-6f ? normal / length : Vector3.UnitZ );
					batch.Uvs.Add( FiniteUv( uvs, i ) );
					if ( surface.LayerNeedsSecondUv ) batch.Uvs2.Add( FiniteUv( uvs2, i ) );
					batch.Bones?.Add( LeadingBone( mesh, i ) );
					batch.Groups?.Add( mesh.MeshGroup );
					if ( !shown ) continue;
					min = Vector3.Min( min, position );
					max = Vector3.Max( max, position );
				}
				any |= shown;

				// Fox Engine's front faces are clockwise; the axis swap keeps that, so each triangle is reversed
				var triangles = FmdlCoordinates.Triangles( mesh.Indices );
				int firstIndex = batch.Indices.Count;
				foreach ( int index in triangles )
				{
					if ( index < 0 || index >= count ) throw new System.IO.InvalidDataException( $"Mesh {mesh.Index} index {index} is outside its {count} vertices" );
					batch.Indices.Add( first + index );
				}
				AddTangents( batch, first, firstIndex );

				if ( !shown )
				{
					geometry.HiddenMeshes++;
					continue;
				}
				if ( surface.Solid )
				{
					int pointFirst = geometry.SolidPoints.Count;
					for ( int i = 0; i < count; i++ ) geometry.SolidPoints.Add( batch.Positions[first + i] );
					foreach ( int index in triangles ) geometry.SolidIndices.Add( pointFirst + index );
				}
				geometry.DrawnMeshes++;
			}

			geometry.Min = any ? min : Vector3.Zero;
			geometry.Max = any ? max : Vector3.Zero;
			return geometry;
		}

		static bool IsNormalOnlyDecal( FmdlFile model, FmdlMesh mesh )
		{
			if ( mesh.Material < 0 || mesh.Material >= model.Materials.Count ) return false;
			var material = model.Materials[mesh.Material];
			return ( material.Technique ?? "" ).StartsWith( "fox3DDC_", StringComparison.Ordinal )
				&& PropSurface.TextureOf( model, material, "Base_Tex_SRGB" ) == null && PropSurface.TextureOf( model, material, "Base_Tex_LIN" ) == null;
		}

		static bool AllFinite( Vector3[] positions )
		{
			foreach ( var p in positions )
				if ( !float.IsFinite( p.X ) || !float.IsFinite( p.Y ) || !float.IsFinite( p.Z ) ) return false;
			return true;
		}

		static Vector2 FiniteUv( Vector2[] uvs, int i )
		{
			if ( uvs == null || i >= uvs.Length ) return Vector2.Zero;
			var uv = uvs[i];
			return float.IsFinite( uv.X ) && float.IsFinite( uv.Y ) ? uv : Vector2.Zero;
		}

		/// <summary>
		/// Per-vertex tangents for the vertices from <paramref name="first"/> on, from each triangle's texture directions,
		/// with w saying whether increasing V runs along normal × tangent (+1) or against it (-1), so mirrored UVs keep
		/// their normal maps the right way up. The same rule as the Fallout 3 mount's, which the engine draws correctly.
		/// </summary>
		static void AddTangents( PropBatch batch, int first, int firstIndex )
		{
			int count = batch.Positions.Count - first;
			var tangents = new Vector3[count];
			var bitangents = new Vector3[count];
			for ( int i = firstIndex; i + 2 < batch.Indices.Count; i += 3 )
			{
				int a = batch.Indices[i] - first, b = batch.Indices[i + 1] - first, c = batch.Indices[i + 2] - first;
				var e1 = batch.Positions[first + b] - batch.Positions[first + a];
				var e2 = batch.Positions[first + c] - batch.Positions[first + a];
				var d1 = batch.Uvs[first + b] - batch.Uvs[first + a];
				var d2 = batch.Uvs[first + c] - batch.Uvs[first + a];
				float r = d1.X * d2.Y - d2.X * d1.Y;
				if ( MathF.Abs( r ) < 1e-12f ) continue;
				var t = ( e1 * d2.Y - e2 * d1.Y ) / r;
				var bt = ( e2 * d1.X - e1 * d2.X ) / r;
				tangents[a] += t; tangents[b] += t; tangents[c] += t;
				bitangents[a] += bt; bitangents[b] += bt; bitangents[c] += bt;
			}

			for ( int i = 0; i < count; i++ )
			{
				var n = batch.Normals[first + i];
				var t = tangents[i] - n * Vector3.Dot( n, tangents[i] );
				if ( t.LengthSquared() < 1e-12f ) t = Vector3.Cross( n, MathF.Abs( n.Z ) < 0.9f ? Vector3.UnitZ : Vector3.UnitX );
				t = Vector3.Normalize( t );
				float sign = Vector3.Dot( Vector3.Cross( n, t ), bitangents[i] ) < 0 ? -1f : 1f;
				batch.Tangents.Add( new Vector4( t, sign ) );
			}
		}
	}
}
