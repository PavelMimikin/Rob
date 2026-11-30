namespace DevToDev.Migration.Gzip
{
	internal sealed class ZlibCodec
	{
		internal uint _Adler32;

		public int AvailableBytesIn;

		public int AvailableBytesOut;

		public CompressionLevel CompressLevel;

		internal DeflateManager dstate;

		public byte[] InputBuffer;

		internal InflateManager istate;

		public string Message;

		public int NextIn;

		public int NextOut;

		public byte[] OutputBuffer;

		public CompressionStrategy Strategy;

		public long TotalBytesIn;

		public long TotalBytesOut;

		public int WindowBits;

		public int Adler32
		{
			get
			{
				return 0;
			}
		}

		public ZlibCodec()
		{
		}

		public ZlibCodec(CompressionMode mode)
		{
		}

		public int InitializeInflate()
		{
			return 0;
		}

		public int InitializeInflate(bool expectRfc1950Header)
		{
			return 0;
		}

		public int InitializeInflate(int windowBits)
		{
			return 0;
		}

		public int InitializeInflate(int windowBits, bool expectRfc1950Header)
		{
			return 0;
		}

		public int Inflate(FlushType flush)
		{
			return 0;
		}

		public int EndInflate()
		{
			return 0;
		}

		public int SyncInflate()
		{
			return 0;
		}

		public int InitializeDeflate()
		{
			return 0;
		}

		public int InitializeDeflate(CompressionLevel level)
		{
			return 0;
		}

		public int InitializeDeflate(CompressionLevel level, bool wantRfc1950Header)
		{
			return 0;
		}

		public int InitializeDeflate(CompressionLevel level, int bits)
		{
			return 0;
		}

		public int InitializeDeflate(CompressionLevel level, int bits, bool wantRfc1950Header)
		{
			return 0;
		}

		private int _InternalInitializeDeflate(bool wantRfc1950Header)
		{
			return 0;
		}

		public int Deflate(FlushType flush)
		{
			return 0;
		}

		public int EndDeflate()
		{
			return 0;
		}

		public void ResetDeflate()
		{
		}

		public int SetDeflateParams(CompressionLevel level, CompressionStrategy strategy)
		{
			return 0;
		}

		public int SetDictionary(byte[] dictionary)
		{
			return 0;
		}

		internal void flush_pending()
		{
		}

		internal int read_buf(byte[] buf, int start, int size)
		{
			return 0;
		}
	}
}
