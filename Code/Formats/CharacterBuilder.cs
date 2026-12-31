using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;

namespace FoxEngine.Formats
{
	using System.Numerics;

	/// <summary>
	/// Builds a <see cref="CharacterRecipe"/> into one skinned <see cref="CharacterGeometry"/>, the way the game puts a
	/// person together at runtime, but once, ahead of time:
	/// <list type="number">
	/// <item><b>Pieces.</b> Every recipe model, read from the package index by path. Variations can attach more models
	/// (a soldier's face variation attaches the head, hair variations the hair): those bound to bones join as pieces too.
	/// Models hung at a connection point ("CNP_...": glasses, a beret, D-Dog's knife), named by the recipe's .parts or
	/// by the variations applied, are added last by <see cref="CharacterAttachments"/>, rigid on their point's bone.</item>
	/// <item><b>Skeleton.</b> The main body's bones, in order, then every other piece's bones that the body lacks. Every
	/// MGSV model names its bones with the same StrCode64 hashes ("SKL_004_HEAD"), so pieces are matched by hash. A bone
	/// the body lacks joins under its own parent (itself matched or added), placed at that parent plus its own offset
	/// from it in the piece.</item>
	/// <item><b>Placement.</b> Each piece is modelled in its own space: a face's origin is its chest bone, so its head
	/// sits 15 cm lower than the body's. The game binds the piece's bones to the body's, so a vertex ends up at
	/// sum over its influences of weight * (vertex - piece bone + body bone). With no bind rotations (Fox stores none)
	/// that is exact; it is baked into the vertices here, so the result needs no bone merging at spawn time.</item>
	/// <item><b>Variations.</b> Per piece: the mesh groups' own visibility flags, then the piece's default variation
	/// (<see cref="FormVariationLibrary.FindDefault"/>, as props get) unless a recipe variation targets the piece, then
	/// the recipe's variations in order, then the piece's <see cref="TableDressing"/> (colours the game fills in from
	/// outside the model: the avatar's hair, the chopper's photo wall). A variation never hides or shows groups of a
	/// model it attaches itself (the avatar's face variation hides the body's own head group, which is also the root
	/// group of the face it brings). Of each variation: its fixed changes, then one option of each choice
	/// (<see cref="FovaOutfit.Pick"/> with <see cref="CharacterRecipe.Choices"/>): the first look, and of a soldier's
	/// equipment (helmet, cap, goggles, gas mask, chest rig, armour) only what the recipe asks for or a plain soldier
	/// wears, never every alternative at once. Hide and show lists switch groups by name (StrCode32); texture
	/// swaps replace a material's texture by role. A mesh draws when it isn't a shadow proxy and its group and every
	/// parent group are visible.</item>
	/// <item><b>Meshes.</b> Highest level of detail only, converted to s&amp;box space like props
	/// (<see cref="FmdlCoordinates"/>), batched per piece and look, with at most four influences per vertex (the
	/// strongest of up to eight), normalised to sum to 1.</item>
	/// </list>
	/// Engine-neutral. One builder can serve many recipes; it is thread-safe once built.
	/// </summary>
	public sealed class CharacterBuilder
	{
		/// <summary>Skeletons larger than this can't be skinned in s&amp;box (vertex bone indices are bytes).</summary>
		public const int MaxBones = 256;

		readonly PackageIndex packages;
		readonly FormVariationLibrary variations;
		readonly FmdlNames names;
		readonly TableDressing dressing;
		readonly CharacterAttachments attachments;
		readonly object gate = new object();
		Dictionary<ulong, PackagedFile> modelsByHash;

		/// <param name="packages">Where the models are read from.</param>
		/// <param name="variations">The game's form variations; null for a game without (Ground Zeroes): recipe variations
		/// are then reported as not found and only each model's own group flags count.</param>
		/// <param name="names">Material and role names models are read with, plus any bone names known; may be null.</param>
		/// <param name="dressing">Fills the flat-white colours the game dresses from outside the model; null for none (Ground Zeroes).</param>
		/// <param name="partsNames">Names for the hashed strings of Ground Zeroes' .parts, for their connection-point models; may be null.</param>
		public CharacterBuilder( PackageIndex packages, FormVariationLibrary variations, FmdlNames names, TableDressing dressing = null, FoxDataNames partsNames = null )
		{
			this.packages = packages ?? throw new ArgumentNullException( nameof( packages ) );
			this.variations = variations;
			this.names = names ?? FmdlNames.CreateDefault();
			this.dressing = dressing;
			attachments = new CharacterAttachments( packages, variations, this.names, partsNames );
		}

		/// <summary>
		/// Builds the recipe. Never throws for missing or damaged data: whatever can't be used is listed in
		/// <see cref="CharacterGeometry.Problems"/>, and a recipe whose main body can't be read comes back empty.
		/// </summary>
		public CharacterGeometry Build( CharacterRecipe recipe )
		{
			if ( recipe == null ) throw new ArgumentNullException( nameof( recipe ) );
			var geometry = new CharacterGeometry { Recipe = recipe };
			foreach ( var path in recipe.Models ) AddPiece( geometry, path, "recipe" );
			if ( geometry.Pieces.Count == 0 || recipe.Models.Count == 0 || !string.Equals( geometry.Pieces[0].Path, recipe.Models[0], StringComparison.OrdinalIgnoreCase ) )
			{
				geometry.Problems.Add( "the main body couldn't be read; nothing built" );
				geometry.Pieces.Clear();
				return geometry;
			}

			// Each piece's changes: its default first, then the recipe's variations; models they attach become pieces
			var changes = new List<List<FovaDefault>>();
			if ( variations == null && recipe.Variations.Count > 0 ) geometry.Problems.Add( "this game's form variations aren't read; the recipe's variations are left out" );
			for ( int p = 0; p < geometry.Pieces.Count; p++ )
			{
				var piece = geometry.Pieces[p];
				var list = new List<FovaDefault>();
				changes.Add( list );
				if ( variations == null ) continue;
				bool dressed = false;
				foreach ( var path in recipe.Variations )
				{
					var described = variations.Describe( path, piece.Model, piece.File.Package, recipe.Choices );
					if ( described == null )
					{
						if ( p == 0 ) geometry.Problems.Add( $"variation {path} not found" );
						continue;
					}
					list.Add( described );
					dressed |= Targets( piece.Model, described );
					if ( p == 0 ) Attach( geometry, described );
				}

				// The model's own default goes first, unless the recipe dresses this model itself: the game puts exactly one
				// body variation on a body, and the default is only a guess for when nothing says which (a soldier body's
				// guessed default is the Diamond Dogs version of the outfit, whose extra gear the recipe's variation never hides)
				var own = variations.FindDefault( piece.Path, piece.Model, piece.File.Package );
				if ( own != null && !dressed ) list.Insert( 0, own );
				else if ( own != null ) piece.Variations.Add( $"default {Path.GetFileName( own.Variation.Path )} ({own.Rule}) skipped: the recipe's variations dress this model" );

				// Last, the colours the game fills in from outside the model, judged on what the list above leaves white
				var dressedBy = dressing?.Find( piece.Path, piece.Model, piece.File.Package, Combined( piece, list ) );
				if ( dressedBy?.Variation != null ) list.Add( dressedBy.Variation );
			}

			MergeSkeleton( geometry );
			var outfit = PlanBodyGroups( geometry, changes );
			for ( int p = 0; p < geometry.Pieces.Count; p++ ) AddMeshes( geometry, p, changes[p], outfit );
			FinishBodyGroups( geometry, outfit );
			if ( variations != null ) PlanMaterialGroups( geometry, changes );

			// Models hung at connection points, from the .parts and from the variations just applied (the chosen options only).
			// Before pruning, so their carrying bones count as used, and before standing on the origin, so they are raised too.
			attachments.Attach( geometry, changes.SelectMany( c => c ) );

			if ( geometry.Bones.Count > MaxBones ) Prune( geometry );
			if ( geometry.Bones.Count > MaxBones ) Fold( geometry );
			if ( geometry.Bones.Count > MaxBones )
				geometry.Problems.Add( $"the merged skeleton has {geometry.Bones.Count} bones, more than the {MaxBones} s&box can skin" );

			// Fox puts the origin at the hips; s&box stands a character on its origin (player models, NPCs)
			geometry.StandOnOrigin();
			return geometry;
		}

		/// <summary>Reads one model into a new piece; false (and a problem noted) when it can't be.</summary>
		bool AddPiece( CharacterGeometry geometry, string path, string addedBy )
		{
			foreach ( var existing in geometry.Pieces )
				if ( string.Equals( existing.Path, path, StringComparison.OrdinalIgnoreCase ) ) return false;
			if ( path == null || !packages.TryGet( path, out var file ) )
			{
				geometry.Problems.Add( $"model {path} not found" );
				return false;
			}
			FmdlFile model;
			try
			{
				model = FmdlFile.Read( packages.ReadMemory( file ).Span, names );
			}
			catch ( Exception e ) when ( e is InvalidDataException || e is IOException || e is ArgumentException || e is IndexOutOfRangeException )
			{
				geometry.Problems.Add( $"model {path} couldn't be read: {e.Message}" );
				return false;
			}
			if ( model.Bones.Count == 0 )
			{
				geometry.Problems.Add( $"model {path} has no skeleton; left out" );
				return false;
			}
			geometry.Pieces.Add( new CharacterPiece { Path = file.Path, File = file, Model = model, AddedBy = addedBy } );
			return true;
		}

		/// <summary>Adds the models a recipe variation binds to bones (connection-point ones are left to <see cref="CharacterAttachments"/>).</summary>
		void Attach( CharacterGeometry geometry, FovaDefault variation )
		{
			foreach ( var attachment in variation.Attachments )
			{
				if ( attachment.Model == 0 ) continue;
				var file = ModelByHash( attachment.Model );
				if ( file == null )
				{
					geometry.Problems.Add( $"{variation.Variation.Path} attaches model {attachment.Model:x16}, which isn't in the packages" );
					continue;
				}
				// Hung at a connection point: CharacterAttachments places it once the skeleton is merged
				if ( attachment.ConnectPoint != 0 ) continue;
				AddPiece( geometry, file.Path, variation.Variation.Path );
			}
		}

		/// <summary>A model by the PathCode64 a variation stores (the QAR hash of its path with extension), or null.</summary>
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
						// Some tables store the path hash without the extension bits
						key &= 0xFFFFFFFFFFFFUL;
						if ( !modelsByHash.ContainsKey( key ) ) modelsByHash.Add( key, file );
					}
				}
				if ( modelsByHash.TryGetValue( hash, out var found ) ) return found;
				return modelsByHash.TryGetValue( hash & 0xFFFFFFFFFFFFUL, out found ) ? found : null;
			}
		}

		/// <summary>The main body's skeleton, then every other piece's bones it lacks; fills each piece's bone map and offset.</summary>
		void MergeSkeleton( CharacterGeometry geometry )
		{
			var body = geometry.Pieces[0];
			body.BoneMap = new int[body.Model.Bones.Count];
			for ( int b = 0; b < body.Model.Bones.Count; b++ )
			{
				var bone = body.Model.Bones[b];
				int known = geometry.FindBone( bone.NameHash );
				if ( known >= 0 )
				{
					// The same name twice in one model: the first stands for both
					body.BoneMap[b] = known;
					continue;
				}
				body.BoneMap[b] = geometry.AddBone( new CharacterBone
				{
					Name = BoneName( bone ),
					NameHash = bone.NameHash,
					FoxPosition = Fox( bone.WorldPosition ),
				} );
			}
			// Parents once every bone has its index (a file could list a child before its parent)
			for ( int b = 0; b < body.Model.Bones.Count; b++ )
			{
				int parent = body.Model.Bones[b].Parent;
				int merged = body.BoneMap[b];
				if ( merged == b && parent >= 0 && parent < body.BoneMap.Length && body.BoneMap[parent] != merged ) geometry.Bones[merged].Parent = body.BoneMap[parent];
			}
			body.MatchedBones = body.Model.Bones.Count;
			geometry.BaseBones = geometry.Bones.Count;

			for ( int p = 1; p < geometry.Pieces.Count; p++ ) MergePiece( geometry, p );
			Reorder( geometry );
			foreach ( var bone in geometry.Bones ) bone.Position = FmdlCoordinates.Position( bone.FoxPosition );
		}

		void MergePiece( CharacterGeometry geometry, int p )
		{
			var piece = geometry.Pieces[p];
			var bones = piece.Model.Bones;
			piece.BoneMap = new int[bones.Count];
			for ( int b = 0; b < bones.Count; b++ ) piece.BoneMap[b] = geometry.FindBone( bones[b].NameHash );

			// How far the piece's space is from the body's, from the bones both have
			var sum = Vector3.Zero;
			int matched = 0;
			for ( int b = 0; b < bones.Count; b++ )
			{
				if ( piece.BoneMap[b] < 0 ) continue;
				sum += geometry.Bones[piece.BoneMap[b]].FoxPosition - Fox( bones[b].WorldPosition );
				matched++;
			}
			piece.MatchedBones = matched;
			piece.Offset = matched > 0 ? sum / matched : Vector3.Zero;
			for ( int b = 0; b < bones.Count; b++ )
				if ( piece.BoneMap[b] >= 0 )
					piece.OffsetSpread = MathF.Max( piece.OffsetSpread, Vector3.Distance( geometry.Bones[piece.BoneMap[b]].FoxPosition - Fox( bones[b].WorldPosition ), piece.Offset ) );
			if ( matched == 0 ) geometry.Problems.Add( $"{piece.Path} shares no bone with the body; it is hung from the body's root as modelled" );

			for ( int b = 0; b < bones.Count; b++ ) Join( geometry, piece, b, 0 );
		}

		/// <summary>Gives a piece's bone its merged index, adding it (and any unmatched ancestors) to the skeleton.</summary>
		int Join( CharacterGeometry geometry, CharacterPiece piece, int b, int depth )
		{
			if ( piece.BoneMap[b] >= 0 ) return piece.BoneMap[b];
			var bone = piece.Model.Bones[b];
			int parent = bone.Parent >= 0 && bone.Parent < piece.Model.Bones.Count && bone.Parent != b && depth < 256 ? Join( geometry, piece, bone.Parent, depth + 1 ) : -1;
			// Placed off its parent as in the piece, or (a root the body lacks) where the piece's offset puts it
			var position = parent >= 0
				? geometry.Bones[parent].FoxPosition + Fox( bone.WorldPosition ) - Fox( piece.Model.Bones[bone.Parent].WorldPosition )
				: Fox( bone.WorldPosition ) + piece.Offset;
			int index = geometry.AddBone( new CharacterBone
			{
				Name = BoneName( bone ),
				NameHash = bone.NameHash,
				Parent = parent >= 0 ? parent : 0,
				FoxPosition = position,
				Piece = geometry.Pieces.IndexOf( piece ),
			} );
			piece.BoneMap[b] = index;
			piece.AddedBones++;
			piece.Added.Add( geometry.Bones[index].Name );
			return index;
		}

		/// <summary>Sorts the skeleton so every parent comes before its children (s&amp;box adds bones by parent name), remapping the pieces.</summary>
		static void Reorder( CharacterGeometry geometry )
		{
			var bones = geometry.Bones;
			var order = new List<int>( bones.Count );
			var state = new byte[bones.Count];
			for ( int i = 0; i < bones.Count; i++ ) Visit( i );
			void Visit( int i )
			{
				// Iterative climb: the first unplaced ancestor goes first
				var chain = new List<int>();
				for ( int at = i; at >= 0 && state[at] == 0 && chain.Count < 512; at = bones[at].Parent )
				{
					state[at] = 1;
					chain.Add( at );
				}
				for ( int k = chain.Count - 1; k >= 0; k-- )
				{
					state[chain[k]] = 2;
					order.Add( chain[k] );
				}
			}

			bool same = true;
			for ( int i = 0; i < order.Count && same; i++ ) same = order[i] == i;
			if ( same ) return;

			var newIndex = new int[bones.Count];
			for ( int i = 0; i < order.Count; i++ ) newIndex[order[i]] = i;
			var sorted = new List<CharacterBone>( bones.Count );
			foreach ( int old in order )
			{
				var bone = bones[old];
				if ( bone.Parent >= 0 ) bone.Parent = newIndex[bone.Parent];
				sorted.Add( bone );
			}
			var pieces = geometry.Pieces;
			foreach ( var piece in pieces )
				for ( int b = 0; b < piece.BoneMap.Length; b++ )
					if ( piece.BoneMap[b] >= 0 ) piece.BoneMap[b] = newIndex[piece.BoneMap[b]];
			geometry.ReplaceBones( sorted );
		}

		/// <summary>
		/// Shrinks a skeleton too big to skin (the customisable avatar's face rig has about 300 bones): bones that move no
		/// vertex and have no such bone below them are dropped, except the main skeleton's (<see cref="CharacterRagdoll"/>'s
		/// known names). Nothing drawn changes; a later stage animating those bones would need them back.
		/// </summary>
		static void Prune( CharacterGeometry geometry )
		{
			var bones = geometry.Bones;
			var keep = new bool[bones.Count];
			void KeepWithAncestors( int bone )
			{
				foreach ( int at in geometry.Ancestry( bone ) )
				{
					if ( keep[at] ) break;
					keep[at] = true;
				}
			}
			KeepWithAncestors( 0 );
			foreach ( var batch in geometry.Batches )
				for ( int i = 0; i < batch.Bones.Count; i++ )
					if ( batch.Weights[i] > 0 ) KeepWithAncestors( batch.Bones[i] );
			for ( int b = 0; b < bones.Count; b++ )
				if ( CharacterRagdoll.TryGetKnownName( bones[b].NameHash, out _ ) ) KeepWithAncestors( b );

			var newIndex = new int[bones.Count];
			var kept = new List<CharacterBone>();
			for ( int b = 0; b < bones.Count; b++ )
			{
				newIndex[b] = keep[b] ? kept.Count : -1;
				if ( keep[b] ) kept.Add( bones[b] );
			}
			int dropped = bones.Count - kept.Count;
			if ( dropped == 0 ) return;
			// Parents come first and are kept with their children, so their new index is already known
			foreach ( var bone in kept ) if ( bone.Parent >= 0 ) bone.Parent = newIndex[bone.Parent];
			foreach ( var batch in geometry.Batches )
				for ( int i = 0; i < batch.Bones.Count; i++ ) batch.Bones[i] = batch.Weights[i] > 0 ? newIndex[batch.Bones[i]] : 0;
			foreach ( var piece in geometry.Pieces )
				for ( int b = 0; b < piece.BoneMap.Length; b++ )
					if ( piece.BoneMap[b] >= 0 ) piece.BoneMap[b] = newIndex[piece.BoneMap[b]];
			geometry.ReplaceBones( kept );
			geometry.PrunedBones = dropped;
		}

		/// <summary>
		/// Shrinks a skeleton that is still too big once unused bones are gone (a costume with about 300 cloth-simulation
		/// bones, "SKL_8xx_CLOT"): the leaf bones moving the fewest vertices hand their weights to their parents and are
		/// dropped, a round at a time, until it fits. The bind pose is unchanged (a bone has no rotation, and a vertex moved
		/// by a bone and its parent sits where it sits); only those bones' own motion is lost, which for cloth the game
		/// simulates anyway. The main skeleton's bones are never folded.
		/// </summary>
		static void Fold( CharacterGeometry geometry )
		{
			int folded = 0;
			for ( int round = 0; round < 64 && geometry.Bones.Count > MaxBones; round++ )
			{
				var bones = geometry.Bones;
				var children = new int[bones.Count];
				var load = new int[bones.Count];
				foreach ( var bone in bones ) if ( bone.Parent >= 0 ) children[bone.Parent]++;
				foreach ( var batch in geometry.Batches )
					for ( int i = 0; i < batch.Bones.Count; i++ )
						if ( batch.Weights[i] > 0 ) load[batch.Bones[i]]++;

				var leaves = new List<int>();
				for ( int b = 1; b < bones.Count; b++ )
					if ( children[b] == 0 && bones[b].Parent >= 0 && !CharacterRagdoll.TryGetKnownName( bones[b].NameHash, out _ ) ) leaves.Add( b );
				if ( leaves.Count == 0 ) break;
				leaves.Sort( ( a, b ) => load[a] != load[b] ? load[a].CompareTo( load[b] ) : b.CompareTo( a ) );
				int take = Math.Min( leaves.Count, bones.Count - MaxBones );

				var into = new int[bones.Count];
				for ( int b = 0; b < bones.Count; b++ ) into[b] = b;
				for ( int k = 0; k < take; k++ ) into[leaves[k]] = bones[leaves[k]].Parent;
				var newIndex = new int[bones.Count];
				var kept = new List<CharacterBone>();
				for ( int b = 0; b < bones.Count; b++ )
				{
					newIndex[b] = into[b] == b ? kept.Count : -1;
					if ( into[b] == b ) kept.Add( bones[b] );
				}
				// A folded bone's parent is never folded in the same round (it has a child, so isn't a leaf)
				foreach ( var bone in kept ) if ( bone.Parent >= 0 ) bone.Parent = newIndex[bone.Parent];
				foreach ( var batch in geometry.Batches )
					for ( int i = 0; i < batch.Bones.Count; i++ ) batch.Bones[i] = newIndex[into[batch.Bones[i]]];
				foreach ( var piece in geometry.Pieces )
					for ( int b = 0; b < piece.BoneMap.Length; b++ )
						if ( piece.BoneMap[b] >= 0 ) piece.BoneMap[b] = newIndex[into[piece.BoneMap[b]]];
				geometry.ReplaceBones( kept );
				folded += take;
			}
			geometry.FoldedBones += folded;
		}

		/// <summary>Applies the variations to a piece's mesh groups, then turns its visible meshes into skinned batches.</summary>
		void AddMeshes( CharacterGeometry geometry, int p, List<FovaDefault> changes, Outfit outfit )
		{
			var piece = geometry.Pieces[p];
			var model = piece.Model;
			var visible = new bool[model.MeshGroups.Count];
			for ( int g = 0; g < visible.Length; g++ ) visible[g] = ShownByDefault( model, g );
			foreach ( var change in changes )
			{
				// A variation's hide and show lists are for the model it dresses, never for one it attaches itself
				bool attachedByThis = AttachedBy( piece, change );
				int hidden = attachedByThis ? 0 : Switch( model, visible, change.HideMeshGroups, false );
				int shown = attachedByThis ? 0 : Switch( model, visible, change.ShowMeshGroups, true );
				int textures = 0;
				foreach ( var swap in change.Textures ) if ( swap.Material >= 0 && swap.Material < model.Materials.Count ) textures++;
				if ( hidden + shown + textures == 0 && change.Rule == "named" ) continue;
				string stem = Path.GetFileName( change.Variation.Path );
				string kind = change.Rule == "named" ? "recipe" : change.Rule == TableDressing.Rule ? "dressing" : "default";
				piece.Variations.Add( $"{kind} {stem} ({change.Rule}): {hidden} groups hidden, {shown} shown, {textures} textures"
					+ ( attachedByThis ? " (groups left alone: this variation attached the model)" : "" )
					+ ( change.Outfit.Length > 0 ? $"; wearing {change.Outfit}" : "" ) );
			}
			piece.GroupVisible = visible;

			var batches = new Dictionary<string, CharacterBatch>();
			var min = geometry.IsEmpty ? new Vector3( float.MaxValue ) : geometry.Min;
			var max = geometry.IsEmpty ? new Vector3( float.MinValue ) : geometry.Max;
			var choices = new List<int>();
			foreach ( var mesh in model.Meshes )
			{
				// Drawn as built, or by only some choices of a body group (gear switched off by default, a look's alternative)
				int group = outfit.Classify( p, model, mesh, visible, choices );
				bool usable = mesh.Positions != null && mesh.Indices != null && mesh.Indices.Length >= 3 && !mesh.Has( FmdlMeshFlags.ShadowOnly );
				if ( !usable || ( group < 0 && !Drawn( model, mesh, visible ) ) )
				{
					piece.HiddenMeshes++;
					continue;
				}
				var surface = PropSurface.Of( model, mesh );
				string key = group < 0 ? surface.Key : $"{surface.Key}|group {group}|{string.Join( ",", choices )}";
				if ( !batches.TryGetValue( key, out var batch ) )
				{
					batch = new CharacterBatch { Piece = p, Package = piece.File.Package, BodyGroup = group };
					if ( group >= 0 ) batch.Choices.AddRange( choices );
					batch.Mesh.Surface = surface;
					batches.Add( key, batch );
					geometry.Batches.Add( batch );
				}
				AddMesh( geometry, piece, mesh, batch, ref min, ref max );
				if ( batch.DrawnByDefault ) piece.DrawnMeshes++;
				else piece.SwitchableMeshes++;
			}
			geometry.Min = geometry.IsEmpty ? Vector3.Zero : min;
			geometry.Max = geometry.IsEmpty ? Vector3.Zero : max;

			// Texture swaps and material table entries, in order: a later variation's wins
			foreach ( var change in changes )
			{
				foreach ( var batch in batches.Values ) batch.Mesh.Surface.ApplyShine( change );
				foreach ( var swap in change.Textures )
				{
					if ( swap.Role == null ) continue;
					if ( swap.Source == null )
					{
						geometry.Problems.Add( $"{Path.GetFileName( change.Variation.Path )}: {swap.Role} {swap.Path ?? swap.Hash.ToString( "x16" )} for {piece.Path} not found" );
						continue;
					}
					foreach ( var batch in batches.Values )
					{
						var surface = batch.Mesh.Surface;
						if ( surface.Material != swap.Material ) continue;
						if ( surface.Overrides == null ) surface.Overrides = new Dictionary<string, FtexSource>();
						surface.Overrides[swap.Role] = swap.Source;
						piece.TextureSwaps++;
					}
				}
			}
		}

		/// <summary>
		/// The body groups a character could get and, per piece, every group choice's mesh group visibility: worked out
		/// before the meshes are batched, so each mesh can be put in the group whose choices draw it differently.
		/// </summary>
		sealed class Outfit
		{
			/// <summary>Candidate groups, in order; only those with a mesh that varies are kept (<see cref="Used"/>).</summary>
			public readonly List<CharacterBodyGroup> Groups = new List<CharacterBodyGroup>();

			/// <summary>Per piece, per group, per choice: visibility of the piece's mesh groups (choice 0 is null: as built).</summary>
			public readonly List<List<bool[]>[]> Visible = new List<List<bool[]>[]>();

			/// <summary>Groups that made the cut (some mesh varies, within s&amp;box's 64 choices).</summary>
			public bool[] Used = Array.Empty<bool>();

			/// <summary>
			/// The group (index into <see cref="Groups"/>) whose choices draw a mesh differently, filling
			/// <paramref name="choices"/> with the choices that draw it; -1 when no used group changes it (it is then drawn
			/// as built or not at all). A mesh changed by two groups goes to the first, judged with the other at its default.
			/// </summary>
			public int Classify( int piece, FmdlFile model, FmdlMesh mesh, bool[] asBuilt, List<int> choices )
			{
				choices.Clear();
				if ( piece >= Visible.Count ) return -1;
				var groups = Visible[piece];
				for ( int g = 0; g < Groups.Count; g++ )
				{
					if ( !Used[g] ) continue;
					choices.Clear();
					var options = groups[g];
					for ( int c = 0; c < options.Count; c++ )
						if ( Drawn( model, mesh, options[c] ?? asBuilt ) ) choices.Add( c );
					if ( choices.Count > 0 && choices.Count < options.Count ) return g;
				}
				choices.Clear();
				return -1;
			}
		}

		/// <summary>Body groups can't have more choices than this in all (s&amp;box keeps them in a 64-bit mask).</summary>
		public const int MaxBodyGroupChoices = 64;

		/// <summary>
		/// The body groups the recipe's variations offer: every choice kind of a recipe variation (on any piece) whose options
		/// switch mesh groups. Equipment first (headgear, goggles, gas mask, throat cover, chest rig, armour), then clothes
		/// looks. Choice 0 is the outfit as built; then each other option of each kind in the group, and "none" for
		/// equipment worn by default. Groups that change no mesh, or would take the model past
		/// <see cref="MaxBodyGroupChoices"/>, are dropped (the latter noted as a problem).
		/// </summary>
		Outfit PlanBodyGroups( CharacterGeometry geometry, List<List<FovaDefault>> changes )
		{
			var outfit = new Outfit();
			var recipe = geometry.Recipe;
			var kinds = new SortedDictionary<int, FovaChoice>();
			foreach ( var list in changes )
				foreach ( var change in list )
				{
					if ( change.Rule != "named" || change.Variation?.Data == null ) continue;
					foreach ( var choice in change.Variation.Data.Choices )
					{
						if ( kinds.ContainsKey( choice.Kind ) ) continue;
						bool switches = false;
						foreach ( var option in choice.Options ) switches |= option.HideMeshGroups.Count > 0 || option.ShowMeshGroups.Count > 0;
						if ( switches ) kinds.Add( choice.Kind, choice );
					}
				}
			if ( kinds.Count == 0 ) return outfit;

			// Equipment before looks; kinds sharing a group name (cap and helmet) share the group
			var order = new List<int>( kinds.Keys );
			order.Sort( ( a, b ) => FovaOutfit.IsEquipment( a ) != FovaOutfit.IsEquipment( b ) ? ( FovaOutfit.IsEquipment( a ) ? -1 : 1 ) : a.CompareTo( b ) );
			var byName = new Dictionary<string, CharacterBodyGroup>();
			foreach ( int kind in order )
			{
				string name = FovaOutfit.GroupName( kind );
				if ( !byName.TryGetValue( name, out var group ) )
				{
					group = new CharacterBodyGroup { Name = name };
					group.Choices.Add( ("", -1, FovaOutfit.None) );
					byName.Add( name, group );
					outfit.Groups.Add( group );
				}
				group.Kinds.Add( kind );
				var choice = kinds[kind];
				int worn = FovaOutfit.Pick( choice, recipe.Choices );
				for ( int option = 0; option < choice.Options.Count; option++ )
					if ( option != worn ) group.Choices.Add( (FovaOutfit.OptionLabel( kind, option, choice.Options.Count ), kind, option) );
				if ( FovaOutfit.IsEquipment( kind ) && worn != FovaOutfit.None ) group.Choices.Add( ("no " + FovaOutfit.Name( kind ), kind, FovaOutfit.None) );
			}
			// Choice 0's label: what the group's kinds are as built
			foreach ( var group in outfit.Groups )
			{
				var worn = new List<string>();
				foreach ( int kind in group.Kinds )
				{
					int option = FovaOutfit.Pick( kinds[kind], recipe.Choices );
					if ( option != FovaOutfit.None ) worn.Add( FovaOutfit.OptionLabel( kind, option, kinds[kind].Options.Count ) );
				}
				group.Choices[0] = (worn.Count > 0 ? string.Join( " + ", worn ) : "none", -1, FovaOutfit.None);
			}

			// Every choice's visibility, per piece
			foreach ( var piece in geometry.Pieces )
			{
				var perGroup = new List<bool[]>[outfit.Groups.Count];
				int p = outfit.Visible.Count;
				for ( int g = 0; g < outfit.Groups.Count; g++ )
				{
					var group = outfit.Groups[g];
					perGroup[g] = new List<bool[]> { null };
					for ( int c = 1; c < group.Choices.Count; c++ )
					{
						var picks = new Dictionary<int, int>( recipe.Choices );
						picks[group.Choices[c].Kind] = group.Choices[c].Option;
						// A group's other kinds keep their option as built (a helmet choice takes the cap off only if the game's lists do)
						perGroup[g].Add( Visibility( piece, changes[p], picks ) );
					}
				}
				outfit.Visible.Add( perGroup );
			}

			// Keep groups some mesh varies in, in order, within the choice budget
			outfit.Used = new bool[outfit.Groups.Count];
			for ( int g = 0; g < outfit.Groups.Count; g++ ) outfit.Used[g] = true;
			var varies = new bool[outfit.Groups.Count];
			var scratch = new List<int>();
			for ( int p = 0; p < geometry.Pieces.Count; p++ )
			{
				var model = geometry.Pieces[p].Model;
				var asBuilt = Visibility( geometry.Pieces[p], changes[p], null );
				foreach ( var mesh in model.Meshes )
				{
					if ( mesh.Has( FmdlMeshFlags.ShadowOnly ) ) continue;
					int g = outfit.Classify( p, model, mesh, asBuilt, scratch );
					if ( g >= 0 ) varies[g] = true;
				}
			}
			int budget = MaxBodyGroupChoices;
			for ( int g = 0; g < outfit.Groups.Count; g++ )
			{
				outfit.Used[g] = varies[g] && outfit.Groups[g].Choices.Count <= budget;
				if ( outfit.Used[g] ) budget -= outfit.Groups[g].Choices.Count;
				else if ( varies[g] ) geometry.Problems.Add( $"body group {outfit.Groups[g].Name} left out: more than {MaxBodyGroupChoices} body group choices" );
			}
			return outfit;
		}

		/// <summary>Lists the body groups that kept a batch and points the batches at them; checks the box isn't left empty.</summary>
		static void FinishBodyGroups( CharacterGeometry geometry, Outfit outfit )
		{
			var index = new int[outfit.Groups.Count];
			for ( int g = 0; g < outfit.Groups.Count; g++ ) index[g] = -1;
			foreach ( var batch in geometry.Batches )
			{
				if ( batch.BodyGroup < 0 ) continue;
				int g = batch.BodyGroup;
				if ( index[g] < 0 )
				{
					index[g] = -2;
				}
				outfit.Groups[g].Batches++;
			}
			for ( int g = 0; g < outfit.Groups.Count; g++ )
				if ( index[g] == -2 )
				{
					index[g] = geometry.BodyGroups.Count;
					geometry.BodyGroups.Add( outfit.Groups[g] );
				}
			foreach ( var batch in geometry.Batches )
				if ( batch.BodyGroup >= 0 ) batch.BodyGroup = index[batch.BodyGroup];
			// Nothing drawn by default (only switchable gear): no box to stand on
			if ( !geometry.IsEmpty && geometry.Min.X > geometry.Max.X )
			{
				geometry.Min = Vector3.Zero;
				geometry.Max = Vector3.Zero;
			}
		}

		/// <summary>
		/// A piece's mesh group visibility after its change list, as <see cref="AddMeshes"/> applies it: with
		/// <paramref name="picks"/> null the lists as described; otherwise the recipe's variations ("named") are re-read with
		/// those picks (every choice kind, see <see cref="FovaOutfit.Pick"/>) while defaults and dressing stay as described.
		/// </summary>
		static bool[] Visibility( CharacterPiece piece, List<FovaDefault> changes, IReadOnlyDictionary<int, int> picks )
		{
			var model = piece.Model;
			var visible = new bool[model.MeshGroups.Count];
			for ( int g = 0; g < visible.Length; g++ ) visible[g] = ShownByDefault( model, g );
			var hide = new List<uint>();
			var show = new List<uint>();
			foreach ( var change in changes )
			{
				if ( AttachedBy( piece, change ) ) continue;
				if ( picks != null && change.Rule == "named" && change.Variation?.Data != null )
				{
					hide.Clear();
					show.Clear();
					foreach ( var part in FovaOutfit.Applied( change.Variation.Data, picks ) )
					{
						hide.AddRange( part.HideMeshGroups );
						show.AddRange( part.ShowMeshGroups );
					}
					Switch( model, visible, hide, false );
					Switch( model, visible, show, true );
				}
				else
				{
					Switch( model, visible, change.HideMeshGroups, false );
					Switch( model, visible, change.ShowMeshGroups, true );
				}
			}
			return visible;
		}

		/// <summary>Most material groups a character gets (s&amp;box has no set limit; this keeps the dropdown short).</summary>
		public const int MaxMaterialGroups = 16;

		/// <summary>
		/// Material groups: the hands' skin tones when a recipe variation offers them (a soldier body's kind 100 choice,
		/// texture swaps only), named "skin N" by option, with <see cref="CharacterGeometry.DefaultMaterialGroup"/> the one
		/// built; otherwise, for a body dressed by its own default variation (an animal), that variation's texture-only
		/// siblings (<see cref="FormVariationLibrary.TextureAlternatives"/>: the bear's c00 and c01 coats), named "coat
		/// &lt;variation&gt;". One kind only: s&amp;box picks one material group at a time, so looks can't be combined.
		/// </summary>
		void PlanMaterialGroups( CharacterGeometry geometry, List<List<FovaDefault>> changes )
		{
			var groups = new Dictionary<string, CharacterMaterialGroup>();
			var order = new List<CharacterMaterialGroup>();
			CharacterMaterialGroup Group( string name )
			{
				if ( !groups.TryGetValue( name, out var group ) )
				{
					group = new CharacterMaterialGroup { Name = name };
					groups.Add( name, group );
					order.Add( group );
				}
				return group;
			}
			void AddSwaps( CharacterMaterialGroup group, int p, FovaDefault described )
			{
				if ( described == null ) return;
				foreach ( var texture in described.Textures )
				{
					if ( texture.Source == null || texture.Role == null ) continue;
					for ( int b = 0; b < geometry.Batches.Count; b++ )
					{
						var batch = geometry.Batches[b];
						if ( batch.Piece == p && batch.Mesh.Surface.Material == texture.Material ) group.Swaps.Add( (b, texture.Role, texture.Source) );
					}
				}
			}

			// Skin tones, on whichever piece the recipe's variation dresses
			for ( int p = 0; p < geometry.Pieces.Count; p++ )
			{
				var piece = geometry.Pieces[p];
				foreach ( var change in changes[p] )
				{
					if ( change.Rule != "named" || change.Variation?.Data == null ) continue;
					foreach ( var choice in change.Variation.Data.Choices )
					{
						if ( choice.Kind != FovaOutfit.Skin || choice.Options.Count < 2 ) continue;
						bool texturesOnly = true;
						foreach ( var option in choice.Options ) texturesOnly &= option.HideMeshGroups.Count == 0 && option.ShowMeshGroups.Count == 0 && option.Attachments.Count == 0;
						if ( !texturesOnly ) continue;
						for ( int o = 0; o < choice.Options.Count && o < MaxMaterialGroups; o++ )
							AddSwaps( Group( "skin " + o ), p, variations.DescribeChange( change.Variation, choice.Options[o], piece.Model, piece.File.Package ) );
						int worn = FovaOutfit.Pick( choice, geometry.Recipe.Choices );
						if ( worn != FovaOutfit.None && geometry.DefaultMaterialGroup == null ) geometry.DefaultMaterialGroup = "skin " + worn;
					}
				}
			}

			// Otherwise an animal's (or any self-dressed body's) other coats
			if ( order.Count == 0 && geometry.Pieces.Count > 0 )
			{
				var body = geometry.Pieces[0];
				FovaDefault own = null;
				foreach ( var change in changes[0] )
					if ( change.Rule != "named" && change.Rule != TableDressing.Rule && change.Variation?.Data != null && !AttachedBy( body, change ) ) { own = change; break; }
				if ( own != null )
				{
					var alternatives = variations.TextureAlternatives( body.Path, body.Model, own.Variation, body.File.Package, MaxMaterialGroups - 1 );
					if ( alternatives.Count > 0 )
					{
						string Name( FovaDefault coat ) => "coat " + Path.GetFileNameWithoutExtension( coat.Variation.Path );
						AddSwaps( Group( Name( own ) ), 0, own );
						geometry.DefaultMaterialGroup = Name( own );
						foreach ( var coat in alternatives ) AddSwaps( Group( Name( coat ) ), 0, coat );
					}
				}
			}

			foreach ( var group in order )
				if ( group.Swaps.Count > 0 ) geometry.MaterialGroups.Add( group );
			if ( geometry.DefaultMaterialGroup != null && !geometry.MaterialGroups.Exists( g => g.Name == geometry.DefaultMaterialGroup ) ) geometry.DefaultMaterialGroup = null;
			// One group is no choice
			if ( geometry.MaterialGroups.Count < 2 )
			{
				geometry.MaterialGroups.Clear();
				geometry.DefaultMaterialGroup = null;
			}
		}

		/// <summary>True when the piece is a model this variation attached (its hide and show lists aren't meant for it).</summary>
		static bool AttachedBy( CharacterPiece piece, FovaDefault change ) =>
			change?.Variation?.Path != null && string.Equals( piece.AddedBy, change.Variation.Path, StringComparison.OrdinalIgnoreCase );

		/// <summary>
		/// A piece's change list so far as one variation, for <see cref="TableDressing.Find"/>: the texture swaps in order (the
		/// last one per material wins), and every group's visibility after the list (as <see cref="AddMeshes"/> applies it)
		/// as hide and show lists. Null when the list is empty.
		/// </summary>
		static FovaDefault Combined( CharacterPiece piece, List<FovaDefault> list )
		{
			if ( list.Count == 0 ) return null;
			if ( list.Count == 1 && !AttachedBy( piece, list[0] ) ) return list[0];
			var model = piece.Model;
			var visible = new bool[model.MeshGroups.Count];
			for ( int g = 0; g < visible.Length; g++ ) visible[g] = ShownByDefault( model, g );
			var combined = new FovaDefault { Variation = list[list.Count - 1].Variation, Rule = "combined" };
			foreach ( var change in list )
			{
				combined.Textures.AddRange( change.Textures );
				if ( AttachedBy( piece, change ) ) continue;
				Switch( model, visible, change.HideMeshGroups, false );
				Switch( model, visible, change.ShowMeshGroups, true );
			}
			for ( int g = 0; g < visible.Length; g++ )
				( visible[g] ? combined.ShowMeshGroups : combined.HideMeshGroups ).Add( (uint)model.MeshGroups[g].NameHash );
			return combined;
		}

		/// <summary>True when a variation swaps a texture of the model's materials or switches one of its mesh groups.</summary>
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

		/// <summary>Sets the visibility of the groups whose StrCode32 is listed; returns how many of this model's groups matched.</summary>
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

		/// <summary>
		/// Mesh group names (the fmdl's 48-bit name hash) of whole-body stand-ins the game draws only from afar. Every Survive
		/// Wanderer body (zmb1, zmb2, zmb4, zmb5, zmb7, zmb11, zmb12) has one, shown by default: a 660 to 930 triangle body
		/// from head to feet, under the real clothes and limbs, which drawn close up doubles the whole body. No other model
		/// in the three games has a group of that name.
		/// </summary>
		static readonly HashSet<ulong> DistantStandIns = new HashSet<ulong> { 0x4c6dba69992fUL };

		/// <summary>Whether a mesh group starts visible, before any variation: not flagged invisible and not a distant stand-in.</summary>
		static bool ShownByDefault( FmdlFile model, int group )
		{
			var meshGroup = model.MeshGroups[group];
			return !meshGroup.Invisible && !DistantStandIns.Contains( meshGroup.NameHash & 0xFFFFFFFFFFFFUL );
		}

		/// <summary>True when the mesh isn't a shadow proxy and its group and every parent group are visible.</summary>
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

		/// <summary>One mesh's vertices, placed on the merged skeleton and converted to s&amp;box space, with its triangles and influences.</summary>
		void AddMesh( CharacterGeometry geometry, CharacterPiece piece, FmdlMesh mesh, CharacterBatch batch, ref Vector3 min, ref Vector3 max )
		{
			var target = batch.Mesh;
			var surface = target.Surface;
			var modelBones = piece.Model.Bones;
			int first = target.Positions.Count;
			int count = mesh.Positions.Length;
			var uvs = mesh.Uvs[0];
			var uvs2 = surface.LayerNeedsSecondUv ? mesh.Uvs[1] : null;
			var influences = new List<(int Bone, float Weight, int Source)>( 8 );
			int root = piece.BoneMap.Length > 0 ? piece.BoneMap[0] : 0;

			for ( int i = 0; i < count; i++ )
			{
				influences.Clear();
				Gather( mesh.BoneIndices, mesh.BoneWeights, i, influences );
				// The second set extends the first only when the first leaves weight over (true 8-weight skinning). TPP's avatar
				// faces (avm0_type0_def, the Survive player's face) carry a second set that sums to 1 on its own, mostly on bone 0
				// (the waist): mixed in it halves the face's own weights and leaves half of every face vertex on the hips
				float firstSum = 0;
				if ( mesh.BoneWeights != null ) for ( int k = 0; k < 4 && i * 4 + k < mesh.BoneWeights.Length; k++ ) firstSum += Math.Max( 0, mesh.BoneWeights[i * 4 + k] );
				if ( firstSum < 0.99f ) Gather( mesh.BoneIndices2, mesh.BoneWeights2, i, influences );

				// Where the body's bones put the vertex: each influence moves it by (body bone - piece bone)
				var offset = Vector3.Zero;
				float total = 0;
				foreach ( var (_, weight, source) in influences )
				{
					if ( source < 0 || source >= modelBones.Count ) continue;
					offset += ( geometry.Bones[piece.BoneMap[source]].FoxPosition - Fox( modelBones[source].WorldPosition ) ) * weight;
					total += weight;
				}
				offset = total > 0 ? offset / total : piece.Offset;

				var position = FmdlCoordinates.Position( mesh.Positions[i] + offset );
				target.Positions.Add( position );
				var normal = mesh.Normals != null && i < mesh.Normals.Length ? FmdlCoordinates.Direction( mesh.Normals[i] ) : Vector3.UnitZ;
				float length = normal.Length();
				target.Normals.Add( length > 1e-6f ? normal / length : Vector3.UnitZ );
				target.Uvs.Add( uvs != null && i < uvs.Length ? uvs[i] : Vector2.Zero );
				if ( surface.LayerNeedsSecondUv ) target.Uvs2.Add( uvs2 != null && i < uvs2.Length ? uvs2[i] : Vector2.Zero );
				// The box (and so the lift onto the origin) and collision follow the outfit as built, not gear switched off
				if ( batch.DrawnByDefault )
				{
					min = Vector3.Min( min, position );
					max = Vector3.Max( max, position );
				}
				Pack( influences, total > 0 ? -1 : root, batch.Bones, batch.Weights );
			}

			var triangles = FmdlCoordinates.Triangles( mesh.Indices );
			int firstIndex = target.Indices.Count;
			foreach ( int index in triangles )
			{
				if ( index < 0 || index >= count ) throw new InvalidDataException( $"{piece.Path} mesh {mesh.Index} index {index} is outside its {count} vertices" );
				target.Indices.Add( first + index );
			}
			CharacterTangents.Add( target, first, firstIndex );

			if ( surface.Solid && batch.DrawnByDefault )
			{
				int pointFirst = geometry.SolidPoints.Count;
				for ( int i = 0; i < count; i++ ) geometry.SolidPoints.Add( target.Positions[first + i] );
				foreach ( int index in triangles ) geometry.SolidIndices.Add( pointFirst + index );
			}

			// The merged index of each influence, for packing
			void Gather( ushort[] indices, float[] weights, int vertex, List<(int, float, int)> into )
			{
				if ( indices == null || weights == null ) return;
				for ( int k = 0; k < 4; k++ )
				{
					int at = vertex * 4 + k;
					if ( at >= indices.Length || at >= weights.Length ) break;
					float weight = weights[at];
					int source = indices[at];
					if ( !( weight > 0 ) || source >= piece.BoneMap.Length ) continue;
					into.Add( (piece.BoneMap[source], weight, source) );
				}
			}
		}

		/// <summary>
		/// The four strongest influences (the same bone listed twice counts once), normalised to sum to 1, appended as four
		/// indices and four weights. With none, the vertex rides on <paramref name="fallback"/>.
		/// </summary>
		static void Pack( List<(int Bone, float Weight, int Source)> influences, int fallback, List<int> bones, List<float> weights )
		{
			Span<int> top = stackalloc int[4];
			Span<float> topWeight = stackalloc float[4];
			int used = 0;
			if ( fallback < 0 )
			{
				// Merge repeats, then keep the strongest four
				for ( int i = 0; i < influences.Count; i++ )
				{
					int bone = influences[i].Bone;
					float weight = influences[i].Weight;
					bool repeat = false;
					for ( int j = 0; j < i; j++ ) if ( influences[j].Bone == bone ) { repeat = true; break; }
					if ( repeat ) continue;
					for ( int j = i + 1; j < influences.Count; j++ ) if ( influences[j].Bone == bone ) weight += influences[j].Weight;

					int slot = used < 4 ? used++ : -1;
					if ( slot < 0 )
					{
						// Replace the weakest kept one if this is stronger
						int weakest = 0;
						for ( int k = 1; k < 4; k++ ) if ( topWeight[k] < topWeight[weakest] ) weakest = k;
						if ( weight <= topWeight[weakest] ) continue;
						slot = weakest;
					}
					top[slot] = bone;
					topWeight[slot] = weight;
				}
			}
			if ( used == 0 )
			{
				top[0] = Math.Max( fallback, 0 );
				topWeight[0] = 1;
				used = 1;
			}

			// Strongest first
			for ( int a = 0; a < used; a++ )
				for ( int b = a + 1; b < used; b++ )
					if ( topWeight[b] > topWeight[a] )
					{
						(top[a], top[b]) = (top[b], top[a]);
						(topWeight[a], topWeight[b]) = (topWeight[b], topWeight[a]);
					}
			float sum = 0;
			for ( int k = 0; k < used; k++ ) sum += topWeight[k];
			for ( int k = 0; k < 4; k++ )
			{
				bones.Add( k < used ? top[k] : 0 );
				weights.Add( k < used ? topWeight[k] / sum : 0 );
			}
		}

		/// <summary>A bone's name: as stored or known from <see cref="names"/> or the ragdoll's list, else "SKL_" and its hash.</summary>
		string BoneName( FmdlBone bone )
		{
			if ( !string.IsNullOrEmpty( bone.Name ) ) return bone.Name;
			if ( names.TryGet( bone.NameHash, out var name ) ) return name;
			if ( CharacterRagdoll.TryGetKnownName( bone.NameHash, out name ) ) return name;
			return "SKL_" + bone.NameHash.ToString( "x12" );
		}

		static Vector3 Fox( Vector4 v ) => new Vector3( v.X, v.Y, v.Z );
	}

	/// <summary>
	/// Per-vertex tangents for a run of a batch's vertices, from each triangle's texture directions, with w saying
	/// whether increasing V runs along normal × tangent (+1) or against it (-1). The same rule as
	/// <see cref="PropBuilder"/>'s (whose copy is private), so characters and props light alike.
	/// </summary>
	static class CharacterTangents
	{
		public static void Add( PropBatch batch, int first, int firstIndex )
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
