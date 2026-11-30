using System.Runtime.CompilerServices;

namespace System.Reflection.Metadata
{
	[NullableContext(1)]
	[Nullable(0)]
	internal static class PathUtilities
	{
		private const char DirectorySeparatorChar = '\\';

		private const char AltDirectorySeparatorChar = '/';

		private const char VolumeSeparatorChar = ':';

		private static string s_platformSpecificDirectorySeparator;

		private static string PlatformSpecificDirectorySeparator
		{
			get
			{
				return null;
			}
		}

		internal static int IndexOfFileName(string path)
		{
			return 0;
		}

		internal static string GetFileName(string path, bool includeExtension = true)
		{
			return null;
		}

		internal static string CombinePathWithRelativePath(string root, string relativePath)
		{
			return null;
		}
	}
}
