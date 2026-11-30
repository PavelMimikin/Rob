using System.IO;
using System.Runtime.CompilerServices;

namespace System.Reflection.Internal
{
	internal sealed class ReadOnlyUnmanagedMemoryStream : Stream
	{
		private unsafe readonly byte* _data;

		private readonly int _length;

		private int _position;

		public override bool CanRead
		{
			get
			{
				return false;
			}
		}

		public override bool CanSeek
		{
			get
			{
				return false;
			}
		}

		public override bool CanWrite
		{
			get
			{
				return false;
			}
		}

		public override long Length
		{
			get
			{
				return 0L;
			}
		}

		public override long Position
		{
			get
			{
				return 0L;
			}
			set
			{
			}
		}

		public unsafe ReadOnlyUnmanagedMemoryStream(byte* data, int length)
		{
		}

		public override int ReadByte()
		{
			return 0;
		}

		[NullableContext(1)]
		public override int Read(byte[] buffer, int offset, int count)
		{
			return 0;
		}

		public override void Flush()
		{
		}

		public override long Seek(long offset, SeekOrigin origin)
		{
			return 0L;
		}

		public override void SetLength(long value)
		{
		}

		[NullableContext(1)]
		public override void Write(byte[] buffer, int offset, int count)
		{
		}
	}
}
