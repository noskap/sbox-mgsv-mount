using System;
using System.Collections.Generic;

namespace FoxEngine.Formats
{
	using System.Numerics;

	/// <summary>
	/// A prop's collision and weight, worked out from its solid surface (fmdl files hold no collision shapes; the game's
	/// own are in separate physics files, read in a later stage).
	/// <list type="bullet">
	/// <item>Props up to <see cref="LargeProp"/> long collide as one convex hull of their solid surface.</item>
	/// <item>Larger ones (sheds, containers, vehicles) would be filled in by one hull, so their surface is cut into small
	/// slabs instead, as the Fallout 3 mount does: triangles grouped by a coarse grid cell and the way they face, each
	/// group a hull a little thicker than its triangles. That keeps doorways and truck beds open.</item>
	/// <item>Weight is the convex hull's volume times a density guessed from the path (wood, stone or general).</item>
	/// </list>
	/// </summary>
	public sealed class PropPhysics
	{
		/// <summary>Props longer than this, in inches (about 2.5 metres), collide as surface slabs instead of one hull.</summary>
		public const float LargeProp = 100f;

		/// <summary>Weight limits in kilograms, so a building doesn't weigh thousands of tonnes and a nail isn't weightless.</summary>
		public const float MinMass = 0.5f, MaxMass = 2000f;

		const float CubicInchesPerCubicMetre = 61023.7f;

		/// <summary>The convex pieces to collide with (each a point cloud the engine wraps in a hull). Empty when nothing is solid.</summary>
		public List<List<Vector3>> Pieces { get; } = new List<List<Vector3>>();

		/// <summary>True when <see cref="Pieces"/> are surface slabs rather than one hull.</summary>
		public bool Sliced { get; private set; }

		/// <summary>Volume of the convex hull around the whole solid surface, in cubic metres (0 when it is flat).</summary>
		public float HullVolume { get; private set; }

		/// <summary>Kilograms per cubic metre used for <see cref="Mass"/>.</summary>
		public float Density { get; private set; }

		/// <summary>Kilograms.</summary>
		public float Mass { get; private set; }

		/// <summary>The s&amp;box surface name the path suggests ("wood", "concrete", "metal"), or null for the default.</summary>
		public string Surface { get; private set; }

		/// <summary>
		/// Works out the collision and weight of a prop. <paramref name="path"/> (the model's path) picks the material guess.
		/// A model with no solid surface at all collides with everything it draws instead.
		/// </summary>
		public static PropPhysics Build( PropGeometry geometry, string path )
		{
			var physics = new PropPhysics();
			var points = geometry.SolidPoints;
			var indices = geometry.SolidIndices;
			if ( points.Count == 0 )
			{
				// Nothing solid (all foliage cards, hair or glass): collide with everything drawn rather than not at all
				points = new List<Vector3>();
				indices = new List<int>();
				foreach ( var batch in geometry.Batches )
				{
					if ( !geometry.IsShown( batch ) ) continue;
					int first = points.Count;
					points.AddRange( batch.Positions );
					foreach ( int index in batch.Indices ) indices.Add( first + index );
				}
			}
			Guess( path, out float density, out string surface );
			physics.Density = density;
			physics.Surface = surface;
			if ( points.Count == 0 ) return physics;

			var hull = ConvexHull.Build( points );
			var size = geometry.Max - geometry.Min;
			float longest = MathF.Max( size.X, MathF.Max( size.Y, size.Z ) );

			if ( longest > LargeProp )
			{
				physics.Sliced = true;
				physics.Pieces.AddRange( SurfacePieces( points, indices, geometry.Min, longest ) );
			}
			else if ( hull.IsSolid )
			{
				physics.Pieces.Add( hull.Points );
			}
			else
			{
				// Flat (a poster, a sign): a thin box around it, so it still has some thickness to collide with
				physics.Pieces.Add( Slab( points ) );
			}

			// Weight from the hull's volume; a flat prop counts as a quarter-inch thick sheet
			float cubicInches = hull.IsSolid ? hull.Volume : MathF.Max( size.X * size.Y, MathF.Max( size.X * size.Z, size.Y * size.Z ) ) * 0.25f;
			physics.HullVolume = cubicInches / CubicInchesPerCubicMetre;
			physics.Mass = Math.Clamp( physics.HullVolume * density, MinMass, MaxMass );
			return physics;
		}

		/// <summary>
		/// A density from what the path says the thing is, applied to the whole hull. Most props are hollow (crates, barrels,
		/// lockers, containers), so the figures are a fraction of the solid material's: a wooden crate of a cubic metre
		/// weighs 250 kg, an oil drum about 130 kg. Stone and concrete (rocks, sandbags, blocks) are solid.
		/// </summary>
		public static void Guess( string path, out float density, out string surface )
		{
			// Only the object's own folder and file name: words like "iron" hide inside "environ" further up
			string p = ( path ?? "" ).Replace( '\\', '/' ).ToLowerInvariant();
			int scenes = p.LastIndexOf( "/scenes/", StringComparison.Ordinal );
			string folder = scenes > 0 ? p.Substring( 0, scenes ) : p.Substring( 0, Math.Max( 0, p.LastIndexOf( '/' ) ) );
			folder = folder.Substring( folder.LastIndexOf( '/' ) + 1 );
			string parent = scenes > 0 ? p.Substring( 0, scenes - folder.Length - 1 ) : "";
			parent = parent.Substring( parent.LastIndexOf( '/' ) + 1 );
			p = parent + "/" + folder + "/" + p.Substring( p.LastIndexOf( '/' ) + 1 );
			// Survive's crystals first: "crys" folders hold rock-like parts too
			if ( Has( p, "crystal/", "crys0" ) ) { density = 2600; surface = "glass"; return; }
			if ( Has( p, "rock", "stone", "cncr", "concrete", "brick", "brck", "sand_bag", "sandbag", "sndb",
				"rubble", "rbbl", "asphalt", "asph0", "ruins/", "rins0", "cliff", "clff", "foundation", "fndt", "gunny_sack", "gnsc" ) ) { density = 2200; surface = "concrete"; return; }
			if ( Has( p, "wood", "wdbx", "wbox", "plank", "pallet", "plt0", "log0", "pllt0", "timber", "tmbr" ) ) { density = 250; surface = "wood"; return; }
			if ( Has( p, "drum", "barrel", "brrl", "cntn", "container", "metal", "steel", "pipe", "tank",
				"fence/", "fenc0", "gate/", "gate0", "cage/", "cage0", "crane/", "cran0", "machine/", "mchn0", "truck/", "trck0",
				"helicopter/", "hlcp0", "cat_walk", "ctwk0", "handrail", "hndr0", "antenna", "antn0", "ladder", "lddr0", "shutter",
				"shtt0", "duct/", "grate/", "grat0", "iron/", "ship/", "ship0", "carr0", "heliport/", "hlpr0" ) ) { density = 300; surface = "metal"; return; }
			density = 150;
			surface = null;
		}

		static bool Has( string text, params string[] words )
		{
			foreach ( var word in words )
				if ( text.IndexOf( word, StringComparison.Ordinal ) >= 0 ) return true;
			return false;
		}

		/// <summary>The eight corners of the points' box, at least a quarter inch thick on every axis.</summary>
		static List<Vector3> Slab( List<Vector3> points )
		{
			var min = new Vector3( float.MaxValue );
			var max = new Vector3( float.MinValue );
			foreach ( var p in points ) { min = Vector3.Min( min, p ); max = Vector3.Max( max, p ); }
			var centre = ( min + max ) / 2;
			var half = Vector3.Max( ( max - min ) / 2, new Vector3( 0.125f ) );
			var corners = new List<Vector3>( 8 );
			for ( int i = 0; i < 8; i++ )
				corners.Add( centre + new Vector3( ( i & 1 ) != 0 ? half.X : -half.X, ( i & 2 ) != 0 ? half.Y : -half.Y, ( i & 4 ) != 0 ? half.Z : -half.Z ) );
			return corners;
		}

		/// <summary>
		/// The surface cut into convex slabs: triangles grouped by grid cell and by which of the six main directions they
		/// face, each group thickened inwards by two inches. The grid starts at an eighth of the prop's length (at least 16
		/// inches) and is made coarser until at most 256 slabs remain. Ported from the Fallout 3 mount's ModelLoader.
		/// </summary>
		static List<List<Vector3>> SurfacePieces( List<Vector3> points, List<int> indices, Vector3 origin, float longest )
		{
			const int MaxPieces = 256;
			const float Thickness = 2f;
			float cell = MathF.Max( 16f, longest / 8f );

			while ( true )
			{
				var groups = new Dictionary<(int, int, int, int), List<Vector3>>();
				for ( int i = 0; i + 2 < indices.Count; i += 3 )
				{
					Vector3 a = points[indices[i]], b = points[indices[i + 1]], c = points[indices[i + 2]];
					var normal = Vector3.Cross( b - a, c - a );
					float length = normal.Length();
					if ( length < 1e-6f ) continue;
					normal /= length;

					var size = Vector3.Abs( normal );
					int facing = size.X >= size.Y && size.X >= size.Z ? ( normal.X > 0 ? 0 : 1 )
						: size.Y >= size.Z ? ( normal.Y > 0 ? 2 : 3 ) : ( normal.Z > 0 ? 4 : 5 );

					var centre = ( a + b + c - origin * 3 ) / ( 3 * cell );
					var key = ( (int)centre.X, (int)centre.Y, (int)centre.Z, facing );
					List<Vector3> group;
					if ( !groups.TryGetValue( key, out group ) ) groups[key] = group = new List<Vector3>();

					var inset = normal * Thickness;
					group.Add( a ); group.Add( b ); group.Add( c );
					group.Add( a - inset ); group.Add( b - inset ); group.Add( c - inset );
				}

				if ( groups.Count <= MaxPieces || cell > longest )
				{
					var pieces = new List<List<Vector3>>( groups.Count );
					foreach ( var group in groups.Values ) pieces.Add( Reduce( group ) );
					return pieces;
				}
				cell *= 1.5f;
			}
		}

		/// <summary>A slab's points cut down to its hull's corners when there are many (the engine hulls them again anyway).</summary>
		static List<Vector3> Reduce( List<Vector3> group )
		{
			if ( group.Count <= 64 ) return group;
			var hull = ConvexHull.Build( group, 0.25f, 1024 );
			return hull.IsSolid ? hull.Points : group;
		}
	}
}
