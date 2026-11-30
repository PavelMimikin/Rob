using System.IO;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;

namespace System.Reflection.Internal
{
	internal static class FileStreamReadLightUp
	{
		internal static bool readFileNotAvailable;

		internal static bool safeFileHandleNotAvailable;

		[NullableContext(1)]
		internal static bool IsFileStream(Stream stream)
		{
			return false;
		}

		[NullableContext(1)]
		internal static SafeHandle GetSafeFileHandle(Stream stream)
		{
			return null;
		}

		internal unsafe static bool TryReadFile([Nullable(1)] Stream stream, byte* buffer, long start, int size)
		{
			return false;
		}
	}
}
