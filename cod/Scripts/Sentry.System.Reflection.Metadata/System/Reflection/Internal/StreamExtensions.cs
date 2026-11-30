using System.IO;
using System.Runtime.CompilerServices;

namespace System.Reflection.Internal
{
	internal static class StreamExtensions
	{
		internal const int StreamCopyBufferSize = 81920;

		internal unsafe static void CopyTo([Nullable(1)] this Stream source, byte* destination, int size)
		{
		}

		[NullableContext(1)]
		internal static int TryReadAll(this Stream stream, byte[] buffer, int offset, int count)
		{
			return 0;
		}

		[NullableContext(1)]
		internal static int GetAndValidateSize(Stream stream, int size, string streamParameterName)
		{
			return 0;
		}
	}
}
