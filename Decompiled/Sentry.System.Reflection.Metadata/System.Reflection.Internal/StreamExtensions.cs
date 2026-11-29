using System.IO;

namespace System.Reflection.Internal;

internal static class StreamExtensions
{
	internal const int StreamCopyBufferSize = 81920;

	internal unsafe static void CopyTo(this Stream source, byte* destination, int size)
	{
	}

	internal static int TryReadAll(this Stream stream, byte[] buffer, int offset, int count)
	{
		return 0;
	}

	internal static int GetAndValidateSize(Stream stream, int size, string streamParameterName)
	{
		return 0;
	}
}
