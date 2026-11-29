using System;
using System.Buffers;
using Framework.Core.BufferProvider;

namespace Framework.Core.BinaryStream;

public class PooledBinaryWriteStream : BinaryWriteStream, IPooledBinaryWriteStream, IBinaryWriteStream, IDisposable
{
	private readonly IPooledBufferProvider<byte> _bufferProvider;

	public PooledBinaryWriteStream(int capacity = 2048)
		: base(null)
	{
	}

	public PooledBinaryWriteStream(IPooledBufferProvider<byte> bufferProvider)
		: base(null)
	{
	}

	public IMemoryOwner<byte> Detach()
	{
		return null;
	}

	public void Dispose()
	{
	}
}
