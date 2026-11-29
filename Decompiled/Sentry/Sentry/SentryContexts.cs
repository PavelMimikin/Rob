using System.Collections;
using System.Collections.Concurrent;
using System.Collections.Generic;
using System.Text.Json;
using Sentry.Extensibility;
using Sentry.Protocol;

namespace Sentry;

public sealed class SentryContexts : IDictionary<string, object>, ICollection<KeyValuePair<string, object>>, IEnumerable<KeyValuePair<string, object>>, IEnumerable, ISentryJsonSerializable
{
	private readonly ConcurrentDictionary<string, object> _innerDictionary;

	public App App => null;

	public Browser Browser => null;

	public Device Device => null;

	public SentryFeedback? Feedback
	{
		get
		{
			return null;
		}
		set
		{
		}
	}

	public OperatingSystem OperatingSystem => null;

	public Response Response => null;

	public Runtime Runtime => null;

	public Gpu Gpu => null;

	public Trace Trace => null;

	public int Count => 0;

	public bool IsReadOnly => false;

	public object this[string key]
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

	public ICollection<object> Values => null;

	internal SentryContexts Clone()
	{
		return null;
	}

	internal void CopyTo(SentryContexts to)
	{
	}

	public void WriteTo(Utf8JsonWriter writer, IDiagnosticLogger? logger)
	{
	}

	public static SentryContexts FromJson(JsonElement json)
	{
		return null;
	}

	internal void ReplaceWith(SentryContexts? contexts)
	{
	}

	internal SentryContexts? NullIfEmpty()
	{
		return null;
	}

	public IEnumerator<KeyValuePair<string, object>> GetEnumerator()
	{
		return null;
	}

	IEnumerator IEnumerable.GetEnumerator()
	{
		return null;
	}

	public void Add(KeyValuePair<string, object> item)
	{
	}

	public void Clear()
	{
	}

	public bool Contains(KeyValuePair<string, object> item)
	{
		return false;
	}

	public void CopyTo(KeyValuePair<string, object>[] array, int arrayIndex)
	{
	}

	public bool Remove(KeyValuePair<string, object> item)
	{
		return false;
	}

	public void Add(string key, object value)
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

	public bool TryGetValue(string key, out object value)
	{
		value = null;
		return false;
	}
}
