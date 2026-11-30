using System;
using System.Buffers;
using System.Runtime.CompilerServices;

namespace Framework.Core.BinaryStream
{
	public interface IPooledBinaryWriteStream : IBinaryWriteStream, IDisposable
	{
		[System.Runtime.CompilerServices.NullableContext(1)]
		IMemoryOwner<byte> Detach();
	}
}
