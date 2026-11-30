using System;

namespace ZstdNet
{
	public class Compressor : IDisposable
	{
		public readonly CompressionOptions Options;

		private IntPtr cctx;

		public Compressor()
		{
		}

		public Compressor(CompressionOptions options)
		{
		}

		~Compressor()
		{
		}

		public void Dispose()
		{
		}

		private void Dispose(bool disposing)
		{
		}

		public byte[] Wrap(byte[] src)
		{
			return null;
		}

		public byte[] Wrap(ArraySegment<byte> src)
		{
			return null;
		}

		public byte[] Wrap(ReadOnlySpan<byte> src)
		{
			return null;
		}

		public static int GetCompressBound(int size)
		{
			return 0;
		}

		public static ulong GetCompressBoundLong(ulong size)
		{
			return 0uL;
		}

		public int Wrap(byte[] src, byte[] dst, int offset)
		{
			return 0;
		}

		public int Wrap(ArraySegment<byte> src, byte[] dst, int offset)
		{
			return 0;
		}

		public int Wrap(ReadOnlySpan<byte> src, byte[] dst, int offset)
		{
			return 0;
		}

		public int Wrap(ReadOnlySpan<byte> src, Span<byte> dst)
		{
			return 0;
		}
	}
}
