using System;

namespace ZstdNet
{
	public class Decompressor : IDisposable
	{
		public readonly DecompressionOptions Options;

		private IntPtr dctx;

		public Decompressor()
		{
		}

		public Decompressor(DecompressionOptions options)
		{
		}

		~Decompressor()
		{
		}

		public void Dispose()
		{
		}

		private void Dispose(bool disposing)
		{
		}

		public byte[] Unwrap(byte[] src, int maxDecompressedSize = int.MaxValue)
		{
			return null;
		}

		public byte[] Unwrap(ArraySegment<byte> src, int maxDecompressedSize = int.MaxValue)
		{
			return null;
		}

		public byte[] Unwrap(ReadOnlySpan<byte> src, int maxDecompressedSize = int.MaxValue)
		{
			return null;
		}

		public static ulong GetDecompressedSize(byte[] src)
		{
			return 0uL;
		}

		public static ulong GetDecompressedSize(ArraySegment<byte> src)
		{
			return 0uL;
		}

		public static ulong GetDecompressedSize(ReadOnlySpan<byte> src)
		{
			return 0uL;
		}

		public int Unwrap(byte[] src, byte[] dst, int offset, bool bufferSizePrecheck = true)
		{
			return 0;
		}

		public int Unwrap(ArraySegment<byte> src, byte[] dst, int offset, bool bufferSizePrecheck = true)
		{
			return 0;
		}

		public int Unwrap(ReadOnlySpan<byte> src, byte[] dst, int offset, bool bufferSizePrecheck = true)
		{
			return 0;
		}

		public int Unwrap(ReadOnlySpan<byte> src, Span<byte> dst, bool bufferSizePrecheck = true)
		{
			return 0;
		}
	}
}
