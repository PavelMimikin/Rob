using System;

namespace Framework.Core.BufferProvider;

public interface IBufferProvider<T>
{
	Span<T?> GetSpan(int size);
}
