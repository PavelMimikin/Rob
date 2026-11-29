using System.Collections.Immutable;
using System.IO;

namespace System.Reflection.Internal;

internal sealed class ImmutableMemoryStream : Stream
{
	private readonly ImmutableArray<byte> _array;

	private int _position;

	public override bool CanRead => false;

	public override bool CanSeek => false;

	public override bool CanWrite => false;

	public override long Length => 0L;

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

	internal ImmutableMemoryStream(ImmutableArray<byte> array)
	{
	}

	public ImmutableArray<byte> GetBuffer()
	{
		return default;
	}

	public override void Flush()
	{
	}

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

	public override void Write(byte[] buffer, int offset, int count)
	{
	}
}
