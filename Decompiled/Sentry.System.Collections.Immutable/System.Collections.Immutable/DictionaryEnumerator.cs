using System.Collections.Generic;

namespace System.Collections.Immutable;

internal sealed class DictionaryEnumerator<TKey, TValue> : IDictionaryEnumerator, IEnumerator where TKey : notnull where TValue : notnull
{
	private readonly IEnumerator<KeyValuePair<TKey, TValue>> _inner;

	public DictionaryEntry Entry => default;

	public object Key => null;

	public object? Value => null;

	public object Current => null;

	internal DictionaryEnumerator(IEnumerator<KeyValuePair<TKey, TValue>> inner)
	{
	}

	public bool MoveNext()
	{
		return false;
	}

	public void Reset()
	{
	}
}
