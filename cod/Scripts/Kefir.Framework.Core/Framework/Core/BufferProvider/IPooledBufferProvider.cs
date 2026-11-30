using System;
using System.Buffers;
using System.Runtime.CompilerServices;

namespace Framework.Core.BufferProvider
{
	public interface IPooledBufferProvider<T> : IBufferProvider<T>, IDisposable
	{
		[System.Runtime.CompilerServices.NullableContext(1)]
		IMemoryOwner<T> Detach();
	}
}
