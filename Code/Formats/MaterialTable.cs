using System;
using System.Collections.Generic;
using System.IO;

namespace FoxEngine.Formats
{
	using System.Numerics;

	/// <summary>
	/// The game's list of how each kind of material shines (material_params.fmtt): 256 entries of eight floats, which models'
	/// materials pick from by number ("MatParamIndex_0" to "_3"). An entry is
	/// <list type="bullet">
	/// <item>0: how much is reflected head on (F0);</item>
	/// <item>2: how metallic it is, which takes the surface's own colour away;</item>
	/// <item>4 to 6: the colour of what is reflected;</item>
	/// <item>1, 3 and 7: unknown, a coordinate into a highlight lookup, and translucency; not used here.</item>
	/// </list>
	/// </summary>
	public sealed class MaterialTable
	{
		/// <summary>How many entries there are. Materials also use this number to mean none.</summary>
		public const int Count = 256;

		const int EntrySize = 32;

		/// <summary>What isn't in the table: an ordinary non-metal.</summary>
		public static readonly Vector4 Plain = new Vector4( 0.04f, 0.04f, 0.04f, 0 );

		const string Shared = "/Assets/fox/effect/gr_pic/material_params.fmtt";
		const string SharedOnPc = "/Assets/fox/effect/gr_pic/steam/material_params.fmtt";
		const string Survives = "/Assets/ssd/effect/gr_pic/material_params.fmtt";

		readonly Vector4[] entries = new Vector4[Count];

		public MaterialTable( byte[] data )
		{
			if ( data == null || data.Length < Count * EntrySize ) throw new InvalidDataException( "Not a material table" );
			for ( int i = 0; i < Count; i++ )
			{
				int at = i * EntrySize;
				float reflected = BitConverter.ToSingle( data, at );
				var entry = new Vector4( BitConverter.ToSingle( data, at + 16 ) * reflected, BitConverter.ToSingle( data, at + 20 ) * reflected,
					BitConverter.ToSingle( data, at + 24 ) * reflected, BitConverter.ToSingle( data, at + 8 ) );
				bool finite = float.IsFinite( entry.X ) && float.IsFinite( entry.Y ) && float.IsFinite( entry.Z ) && float.IsFinite( entry.W );
				entries[i] = finite ? entry : Plain;
			}
		}

		/// <summary>The colour an entry reflects head on, and in W how metallic it is; <see cref="Plain"/> for a number outside the table.</summary>
		public Vector4 this[int index] => index >= 0 && index < Count ? entries[index] : Plain;

		/// <summary>
		/// A game's table, or null when it has none. Survive has one of its own, with entries for its own materials that the
		/// shared one leaves blank. The Phantom Pain has a second copy for PC, which makes two more entries metal.
		/// Ground Zeroes' has no name in its archive: the reader doesn't know the file type, which is hashed with the path then.
		/// </summary>
		public static MaterialTable Read( FileIndex files, FoxGame game )
		{
			FileLocation location;
			if ( game == FoxGame.Gz ) return files.TryGet( Hashing.HashFileNameLegacy( Shared, false ), out location ) ? new MaterialTable( location.Read() ) : null;
			foreach ( var path in Paths( game ) )
				if ( files.TryGet( path, out location ) ) return new MaterialTable( location.Read() );
			return null;
		}

		static IEnumerable<string> Paths( FoxGame game )
		{
			if ( game == FoxGame.Survive ) yield return Survives;
			yield return SharedOnPc;
			yield return Shared;
		}
	}
}
