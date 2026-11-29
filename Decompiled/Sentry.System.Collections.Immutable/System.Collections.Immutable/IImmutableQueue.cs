using System.Collections.Generic;

namespace System.Collections.Immutable;

internal interface IImmutableQueue<T> : IEnumerable<T>, IEnumerable where T : notnull
{
	bool IsEmpty { get; }

	IImmutableQueue<T> Clear();

	T Peek();

	IImmutableQueue<T> Enqueue(T value);

	IImmutableQueue<T> Dequeue();
}
