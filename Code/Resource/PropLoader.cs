using FoxEngine.Formats;
using FoxEngine.Mounts;

namespace FoxEngine.Resource;

/// <summary>
/// An .fmdl as a static prop model: every mesh the game draws by default, at its highest level of detail, one mesh per
/// look (see <see cref="PropBuilder"/>), with collision worked out from its solid surface and a weight from its hull
/// volume (see <see cref="PropPhysics"/>). Bullets hit the exact surface (a trace mesh). A model with nothing to draw
/// (a shadow caster, a helper) loads empty rather than failing.
/// <para>
/// A model of several mesh groups gets each as a body group, the ones the game hides (broken or alternative parts)
/// included. Choice 0 is how the game draws it and choice 1 the opposite; "body" holds what can't be switched. Collision is
/// always that of the parts drawn by default.
/// </para>
/// <para>
/// Loading is synchronous on the caller's thread. Reading and converting the model is engine-neutral and could run on a
/// worker, but GameTask.RunInThreadAsync posts its completion back to the calling thread's context, so a main-thread
/// load that waited on it would never finish; and the spawn menu can wait on a load synchronously (the Fallout 3 mount
/// hit this). Most of the time goes into the textures, which are loaded at most <see cref="FoxMount.MaxTextureSize"/>
/// across and shared between models.
/// </para>
/// </summary>
internal sealed class PropLoader( PackagedFile file ) : ResourceLoader<FoxMount>
{
	struct Vertex
	{
		[VertexLayout.Position] public Vector3 Position;
		[VertexLayout.Normal] public Vector3 Normal;
		[VertexLayout.Tangent] public Vector4 Tangent;
		[VertexLayout.TexCoord] public Vector2 Uv;
		[VertexLayout.TexCoord( 1 )] public Vector2 Uv2;
	}

	/// <summary>Loads slower than this are logged, so a stall in the spawn menu can be traced to a model.</summary>
	const long SlowMs = 500;

	/// <summary>The body group of what is always drawn, as in <see cref="CharacterLoader"/>.</summary>
	const string BaseGroup = "body";

	/// <summary>Parts a model can have: two choices each, and one for <see cref="BaseGroup"/>.</summary>
	const int MaxParts = ( CharacterBuilder.MaxBodyGroupChoices - 1 ) / 2;

	/// <summary>Picks meshes to leave out of the model, given the model read (a vehicle's interior drops what its body already draws).</summary>
	internal Func<FmdlFile, Predicate<FmdlMesh>> LeaveOut { get; init; }

	protected override object Load()
	{
		var timer = System.Diagnostics.Stopwatch.StartNew();
		PropGeometry geometry;
		PropPhysics physics;
		try
		{
			var model = FmdlFile.Read( Host.Packages.ReadMemory( file ).Span, FoxMount.ModelNames );
			geometry = LeaveOut is null ? PropBuilder.BuildWithParts( model, FoxMount.MeshGroupNames, MaxParts ) : PropBuilder.Build( model, null, false, LeaveOut( model ) );
			// Textures the game swaps in at runtime (animal coats, weapon paint); a failure here only costs the swap
			try
			{
				var fova = Host.Variations?.FindDefault( file.Path, model, file.Package );
				PropBuilder.ApplyVariation( geometry, fova );
				// Then the colours the game fills in from outside the model (TableDressing), so they win
				PropBuilder.ApplyVariation( geometry, Host.Dressing?.Find( file.Path, model, file.Package, fova )?.Variation );
			}
			catch ( Exception e )
			{
				Log.Warning( e, $"{Host.LogName}: couldn't apply the form variation of {file}" );
			}
			physics = PropPhysics.Build( geometry, file.Path );
		}
		catch ( Exception e )
		{
			Log.Warning( e, $"{Host.LogName}: couldn't read model {file}" );
			throw;
		}
		long parseMs = timer.ElapsedMilliseconds;

		var builder = Model.Builder.WithName( Path );
		if ( geometry.Batches.Count == 0 )
		{
			Log.Info( $"{Host.LogName}: {file.Path} has nothing the game draws by default ({geometry.HiddenMeshes} hidden meshes); loaded empty" );
			return builder.Create();
		}

		var bounds = new BBox( ToEngine( geometry.Min ), ToEngine( geometry.Max ) );
		// Hidden parts can reach outside the rest, and mustn't be culled early once shown
		foreach ( var batch in geometry.Batches )
			if ( !geometry.IsShown( batch ) )
				foreach ( var position in batch.Positions ) bounds = bounds.AddPoint( ToEngine( position ) );

		// Every choice in order first, so choice 0 is each group's default and the ones that draw nothing exist
		if ( geometry.Parts.Count > 0 ) builder.AddMesh( null, BaseGroup, 0 );
		foreach ( var part in geometry.Parts )
			for ( int choice = 0; choice < 2; choice++ ) builder.AddMesh( null, part.Name, choice );

		var problems = new List<string>();
		foreach ( var batch in geometry.Batches )
		{
			var vertices = new Vertex[batch.Positions.Count];
			for ( int i = 0; i < vertices.Length; i++ )
			{
				var t = batch.Tangents[i];
				vertices[i] = new Vertex
				{
					Position = ToEngine( batch.Positions[i] ),
					Normal = ToEngine( batch.Normals[i] ),
					Tangent = new Vector4( t.X, t.Y, t.Z, t.W ),
					Uv = new Vector2( batch.Uvs[i].X, batch.Uvs[i].Y ),
					// The second uv set, filled only for layers that need it
					Uv2 = i < batch.Uvs2.Count ? new Vector2( batch.Uvs2[i].X, batch.Uvs2[i].Y ) : Vector2.Zero,
				};
			}

			var material = Host.GetMaterial( batch.Surface, file.Package, problems );
			// s&box names a choice after its first mesh
			var mesh = batch.Part < 0 ? new Mesh( material ) : new Mesh( "shown", material );
			mesh.CreateVertexBuffer<Vertex>( vertices.Length, vertices );
			mesh.CreateIndexBuffer( batch.Indices.Count, batch.Indices );
			mesh.Bounds = bounds;
			if ( geometry.Parts.Count == 0 ) builder.AddMesh( mesh );
			else if ( batch.Part < 0 ) builder.AddMesh( mesh, BaseGroup, 0 );
			else builder.AddMesh( mesh, geometry.Parts[batch.Part].Name, geometry.IsShown( batch ) ? 0 : 1 );
		}

		AddPhysics( builder, geometry, physics );

		var result = builder.Create();
		foreach ( var problem in problems.Distinct().Take( 8 ) ) Log.Warning( $"{Host.LogName}: {file.Path}: {problem}" );
		if ( timer.ElapsedMilliseconds > SlowMs )
			Log.Info( $"{Host.LogName}: {file.Path} took {timer.ElapsedMilliseconds} ms (model {parseMs} ms, the rest textures and materials): "
				+ $"{geometry.Batches.Count} meshes, {geometry.TriangleCount} triangles, {physics.Pieces.Count} collision pieces" );
		return result;
	}

	/// <summary>Collision hulls (or surface slabs for big props), the exact surface for traces, the weight and the surface type.</summary>
	static void AddPhysics( ModelBuilder builder, PropGeometry geometry, PropPhysics physics )
	{
		if ( physics.Pieces.Count == 0 ) return;
		if ( physics.Surface is not null ) builder.WithSurface( physics.Surface );
		builder.WithMass( physics.Mass );
		foreach ( var piece in physics.Pieces )
			builder.AddCollisionHull( piece.Select( ToEngine ).ToList() );

		if ( geometry.SolidIndices.Count > 0 )
			builder.AddTraceMesh( geometry.SolidPoints.Select( ToEngine ).ToList(), geometry.SolidIndices );
	}

	static Vector3 ToEngine( System.Numerics.Vector3 v ) => new( v.X, v.Y, v.Z );
}
