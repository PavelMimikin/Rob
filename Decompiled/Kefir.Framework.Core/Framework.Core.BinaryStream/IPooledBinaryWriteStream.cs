using System;
using System.Buffers;

namespace Framework.Core.BinaryStream;

public interface IPooledBinaryWriteStream : IBinaryWriteStream, IDisposable
{
	IMemoryOwner<byte> Detach();
}
