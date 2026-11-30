using System.Collections;
using System.Collections.Generic;
using System.Diagnostics.CodeAnalysis;
using System.Runtime.CompilerServices;

namespace Framework.Replication.Enum
{
	[System.Runtime.CompilerServices.NullableContext(1)]
	public interface IEnum<T> : IReadOnlyCollection<T>, IEnumerable<T>, IEnumerable
	{
		IEnumerable<string> Keys { get; }

		T this[int index] { get; }

		T this[string key] { get; }

		bool TryFromIndex(int index, [MaybeNullWhen(false)] out T item);

		bool TryFromId(string id, [MaybeNullWhen(false)] out T item);
	}
}
