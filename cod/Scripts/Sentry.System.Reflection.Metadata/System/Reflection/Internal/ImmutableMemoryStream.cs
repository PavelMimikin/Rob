using System.Collections.Immutable;
using System.IO;
using System.Runtime.CompilerServices;

namespace System.Reflection.Internal
{
	internal sealed class ImmutableMemoryStream : Stream
	{
		private readonly System.Collections.Immutable.ImmutableArray<byte> _array;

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

		internal ImmutableMemoryStream(System.Collections.Immutable.ImmutableArray<byte> array)
		{
		}

		public System.Collections.Immutable.ImmutableArray<byte> GetBuffer()
		{
			return default(System.Collections.Immutable.ImmutableArray<byte>);
		}

		public override void Flush()
		{
		}

		[NullableContext(1)]
		public override int Read(byte[] buffer, int offset, int count)
		{
			return 0;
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
