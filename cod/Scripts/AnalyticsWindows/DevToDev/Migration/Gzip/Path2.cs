namespace DevToDev.Migration.Gzip
{
	internal static class Path2
	{
		internal const int MAX_PATH = 260;

		internal const int MAX_DIRECTORY_PATH = 248;

		public static readonly char DirectorySeparatorChar;

		public static readonly char AltDirectorySeparatorChar;

		public static readonly char VolumeSeparatorChar;

		public static readonly char[] InvalidPathChars;

		internal static readonly char[] TrimEndChars;

		private static readonly char[] RealInvalidPathChars;

		private static readonly char[] InvalidFileNameChars;

		public static readonly char PathSeparator;

		internal static readonly int MaxPath;

		internal static readonly int MaxLongPath;

		private static readonly char[] s_Base32Char;

		static Path2()
		{
		}

		internal static void CheckInvalidPathChars(string path, bool checkAdditional = false)
		{
		}

		internal static bool HasIllegalCharacters(string path, bool checkAdditional)
		{
			return false;
		}

		public static string GetFileName(string path)
		{
			return null;
		}
	}
}
