using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;

namespace FoxEngine.Formats
{
	/// <summary>
	/// Which archives make up each game, in priority order, and how to name their files. Shared by the mounts and the
	/// offline verify tool so both read exactly the same data. See docs/STAGE0_RESEARCH.md for how the order was found.
	/// </summary>
	public static class GameLayout
	{
		/// <summary>
		/// The Phantom Pain's archives, relative to the game folder, highest priority first: the patch archives
		/// (master/0), the embedded update (master/1/*/0), data1, then the chunk and texture archives.
		/// SnakeBite replaces master/0/00.dat, 01.dat and master/chunk0.dat with mod content and keeps the vanilla ones as
		/// *.original; those are read instead, so mods never leak into the mount. When a SnakeBite install has no backups,
		/// its a_chunk7/a_texture7 copies of the vanilla patch archives stand in (missing only the mods' replaced lua).
		/// master/e2f*.dat are videos and mgo/ is MGO3, so neither is read.
		/// </summary>
		public static List<string> TppArchives( Func<string, bool> exists, Func<string, IEnumerable<string>> subfolders, out List<string> notes )
		{
			var log = new List<string>();
			notes = log;
			var list = new List<string>();

			string Vanilla( string path, string snakeBiteCopy )
			{
				if ( exists( path + ".original" ) ) return path + ".original";
				if ( exists( snakeBiteCopy ) )
				{
					log.Add( $"{path}: no SnakeBite backup, using {snakeBiteCopy}" );
					return snakeBiteCopy;
				}
				return exists( path ) ? path : null;
			}

			void Add( string path )
			{
				if ( path != null && !list.Contains( path ) ) list.Add( path );
			}

			Add( Vanilla( "master/0/00.dat", "master/a_chunk7.dat" ) );
			Add( Vanilla( "master/0/01.dat", "master/a_texture7.dat" ) );

			foreach ( var update in subfolders( "master/1" ).OrderByDescending( x => x, StringComparer.OrdinalIgnoreCase ) )
			{
				foreach ( var file in new[] { "00.dat", "01.dat" } )
				{
					var path = $"master/1/{update}/0/{file}";
					if ( exists( path ) ) Add( path );
				}
			}

			if ( exists( "master/data1.dat" ) ) Add( "master/data1.dat" );
			Add( exists( "master/chunk0.dat.original" ) ? "master/chunk0.dat.original" : exists( "master/chunk0.dat" ) ? "master/chunk0.dat" : null );

			for ( int i = 1; i <= 4; i++ )
				if ( exists( $"master/chunk{i}.dat" ) ) Add( $"master/chunk{i}.dat" );
			for ( int i = 0; i <= 4; i++ )
				if ( exists( $"master/texture{i}.dat" ) ) Add( $"master/texture{i}.dat" );

			if ( list.Any( x => x.EndsWith( ".original", StringComparison.Ordinal ) ) )
				log.Add( "SnakeBite install: reading the vanilla *.original archives" );

			return list;
		}

		/// <summary>
		/// Metal Gear Survive's archives, highest priority first: the patch (master/0/00.dat, 01.dat), any update under
		/// master/1/*/0 (the game supports them; none ship today), data1, then the chunk and texture archives. Its
		/// foxfs.dat lists chunk0 "afgh" and chunk1 "mafr". All are SQAR version 2. Survive has no mod manager, so
		/// there are no *.original backups to prefer.
		/// </summary>
		public static List<string> SurviveArchives( Func<string, bool> exists, Func<string, IEnumerable<string>> subfolders )
		{
			var list = new List<string>();
			void Add( string path )
			{
				if ( exists( path ) && !list.Contains( path ) ) list.Add( path );
			}

			Add( "master/0/00.dat" );
			Add( "master/0/01.dat" );
			foreach ( var update in subfolders( "master/1" ).OrderByDescending( x => x, StringComparer.OrdinalIgnoreCase ) )
			{
				Add( $"master/1/{update}/0/00.dat" );
				Add( $"master/1/{update}/0/01.dat" );
			}
			Add( "master/data1.dat" );
			for ( int i = 0; i <= 9; i++ ) Add( $"master/chunk{i}.dat" );
			for ( int i = 0; i <= 9; i++ ) Add( $"master/texture{i}.dat" );
			return list;
		}

		/// <summary>Ground Zeroes' candidate archives. data_00.g0s is a video; callers keep only those that pass G0sArchive.IsG0s.</summary>
		public static List<string> GzArchives( Func<string, bool> exists )
		{
			var list = new List<string>();
			for ( int i = 0; i <= 9; i++ )
			{
				var path = $"data_{i:00}.g0s";
				if ( exists( path ) ) list.Add( path );
			}
			return list;
		}

		/// <summary>Dictionary files, relative to the mount's Assets folder (served without the Assets/ prefix).</summary>
		public const string QarDictionary = "dictionary/qar_dictionary.txt";
		public const string GzsDictionary = "dictionary/gzs_dictionary.txt";
		public const string FpkDictionary = "dictionary/fpk_dictionary.txt";

		/// <summary>Names of models' mesh groups, which The Phantom Pain's models only have hashes of.</summary>
		public const string MeshGroupDictionary = "dictionary/mesh_group_dictionary.txt";

		/// <summary>Names TPP archive entries from the QAR dictionary. Returns how many were named.</summary>
		public static int NameTppEntries( IFoxArchive archive, NameDictionary names )
		{
			int named = 0;
			foreach ( var entry in archive.Entries )
			{
				if ( entry.Name == null && names.TryGetQarName( entry.Hash, out var path ) )
				{
					entry.Name = path;
					named++;
				}
			}
			return named;
		}

		/// <summary>Splits dictionary text into its non-empty, trimmed lines.</summary>
		public static List<string> Lines( string text )
		{
			var lines = new List<string>();
			foreach ( var raw in text.Split( '\n' ) )
			{
				var line = raw.Trim();
				if ( line.Length > 0 ) lines.Add( line );
			}
			return lines;
		}

		/// <summary>Reads dictionary text from a reader, one entry per line.</summary>
		public static List<string> Lines( TextReader reader )
		{
			var lines = new List<string>();
			string line;
			while ( (line = reader.ReadLine()) != null )
			{
				line = line.Trim();
				if ( line.Length > 0 ) lines.Add( line );
			}
			return lines;
		}
	}
}
