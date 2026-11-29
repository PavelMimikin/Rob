using System.Collections.Generic;

namespace System.Collections.Immutable;

internal interface IOrderedCollection<out T> : IEnumerable<T>, IEnumerable where T : notnull
{
	int Count { get; }

	T this[int index] { get; }
}
