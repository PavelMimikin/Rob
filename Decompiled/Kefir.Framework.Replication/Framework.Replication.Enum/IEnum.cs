using System.Collections;
using System.Collections.Generic;
using System.Diagnostics.CodeAnalysis;

namespace Framework.Replication.Enum;

public interface IEnum<T> : IReadOnlyCollection<T>, IEnumerable<T>, IEnumerable where T : notnull
{
	IEnumerable<string> Keys { get; }

	T this[int index] { get; }

	T this[string key] { get; }

	bool TryFromIndex(int index, [MaybeNullWhen(false)] out T item);

	bool TryFromId(string id, [MaybeNullWhen(false)] out T item);
}
