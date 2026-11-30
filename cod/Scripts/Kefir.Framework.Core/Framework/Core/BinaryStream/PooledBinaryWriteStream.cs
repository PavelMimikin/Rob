using System;
using System.Buffers;
using System.Runtime.CompilerServices;
using Framework.Core.BufferProvider;

namespace Framework.Core.BinaryStream
{
	public class PooledBinaryWriteStream : BinaryWriteStream, IPooledBinaryWriteStream, IBinaryWriteStream, IDisposable
	{
		[System.Runtime.CompilerServices.Nullable(1)]
		private readonly IPooledBufferProvider<byte> _bufferProvider;

		public PooledBinaryWriteStream(int capacity = 2048)
			: base(null)
		{
		}

		[System.Runtime.CompilerServices.NullableContext(1)]
		public PooledBinaryWriteStream(IPooledBufferProvider<byte> bufferProvider)
			: base(null)
		{
		}

		[System.Runtime.CompilerServices.NullableContext(1)]
		public IMemoryOwner<byte> Detach()
		{
			return null;
		}

		public void Dispose()
		{
		}
	}
}
