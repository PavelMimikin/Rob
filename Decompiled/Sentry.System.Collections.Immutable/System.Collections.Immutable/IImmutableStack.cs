using System.Collections.Generic;

namespace System.Collections.Immutable;

internal interface IImmutableStack<T> : IEnumerable<T>, IEnumerable where T : notnull
{
	bool IsEmpty { get; }

	IImmutableStack<T> Clear();

	IImmutableStack<T> Push(T value);

	IImmutableStack<T> Pop();

	T Peek();
}
