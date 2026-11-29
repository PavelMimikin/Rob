using System.IO;
using System.Runtime.InteropServices;

namespace System.Reflection.Internal;

internal static class FileStreamReadLightUp
{
	internal static bool readFileNotAvailable;

	internal static bool safeFileHandleNotAvailable;

	internal static bool IsFileStream(Stream stream)
	{
		return false;
	}

	internal static SafeHandle GetSafeFileHandle(Stream stream)
	{
		return null;
	}

	internal unsafe static bool TryReadFile(Stream stream, byte* buffer, long start, int size)
	{
		return false;
	}
}
