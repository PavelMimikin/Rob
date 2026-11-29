using System.Collections;
using System.Collections.Generic;

namespace Sentry.Internal;

internal class RedactedHeaders : IDictionary<string, string>, ICollection<KeyValuePair<string, string>>, IEnumerable<KeyValuePair<string, string>>, IEnumerable
{
	private static readonly string[] SensitiveKeys;

	private readonly Dictionary<string, string> _inner;

	public string this[string key]
	{
		get
		{
			return null;
		}
		set
		{
		}
	}

	public ICollection<string> Keys => null;

	public ICollection<string> Values => null;

	public int Count => 0;

	public bool IsReadOnly => false;

	private static string Redact(string key, string value)
	{
		return null;
	}

	public void Add(string key, string value)
	{
	}

	public bool ContainsKey(string key)
	{
		return false;
	}

	public bool Remove(string key)
	{
		return false;
	}

	public bool TryGetValue(string key, out string value)
	{
		value = null;
		return false;
	}

	public void Add(KeyValuePair<string, string> item)
	{
	}

	public void Clear()
	{
	}

	public bool Contains(KeyValuePair<string, string> item)
	{
		return false;
	}

	public void CopyTo(KeyValuePair<string, string>[] array, int arrayIndex)
	{
	}

	public bool Remove(KeyValuePair<string, string> item)
	{
		return false;
	}

	public IEnumerator<KeyValuePair<string, string>> GetEnumerator()
	{
		return null;
	}

	IEnumerator IEnumerable.GetEnumerator()
	{
		return null;
	}

	public static implicit operator RedactedHeaders(Dictionary<string, string> source)
	{
		return null;
	}
}
