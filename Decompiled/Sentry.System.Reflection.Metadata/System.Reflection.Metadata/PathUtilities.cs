namespace System.Reflection.Metadata;

internal static class PathUtilities
{
	private const char DirectorySeparatorChar = '\\';

	private const char AltDirectorySeparatorChar = '/';

	private const char VolumeSeparatorChar = ':';

	private static string s_platformSpecificDirectorySeparator;

	private static string PlatformSpecificDirectorySeparator => null;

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
