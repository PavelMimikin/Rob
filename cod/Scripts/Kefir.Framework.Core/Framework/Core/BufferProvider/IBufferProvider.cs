using System;
using System.Runtime.CompilerServices;

namespace Framework.Core.BufferProvider
{
	[System.Runtime.CompilerServices.NullableContext(2)]
	public interface IBufferProvider<T>
	{
		Span<T> GetSpan(int size);
	}
}
