using System;
using System.Buffers;

namespace Framework.Core.BufferProvider;

public interface IPooledBufferProvider<T> : IBufferProvider<T>, IDisposable
{
	IMemoryOwner<T> Detach();
}
