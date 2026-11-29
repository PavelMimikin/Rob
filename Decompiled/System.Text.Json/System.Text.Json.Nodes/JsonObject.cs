using System.Collections;
using System.Collections.Generic;
using System.Diagnostics;
using System.Diagnostics.CodeAnalysis;

namespace System.Text.Json.Nodes;

[DebuggerDisplay("JsonObject[{Count}]")]
[DebuggerTypeProxy(typeof(DebugView))]
public sealed class JsonObject : JsonNode, IDictionary<string, JsonNode>, ICollection<KeyValuePair<string, JsonNode>>, IEnumerable<KeyValuePair<string, JsonNode>>, IEnumerable, IList<KeyValuePair<string, JsonNode>>
{
	[ExcludeFromCodeCoverage]
	private sealed class DebugView
	{
	}

	private JsonElement? _jsonElement;

	private OrderedDictionary<string, JsonNode> _dictionary;

	private OrderedDictionary<string, JsonNode?> Dictionary => null;

	public int Count => 0;

	ICollection<string> IDictionary<string, JsonNode>.Keys => null;

	ICollection<JsonNode?> IDictionary<string, JsonNode>.Values => null;

	bool ICollection<KeyValuePair<string, JsonNode>>.IsReadOnly => false;

	KeyValuePair<string, JsonNode?> IList<KeyValuePair<string, JsonNode>>.this[int index]
	{
		get
		{
			return default;
		}
		set
		{
		}
	}

	public JsonObject(JsonNodeOptions? options = null)
	{
	}

	internal JsonObject(JsonElement element, JsonNodeOptions? options = null)
	{
	}

	private protected override JsonNode GetItem(int index)
	{
		return null;
	}

	private protected override void SetItem(int index, JsonNode value)
	{
	}

	public bool TryGetPropertyValue(string propertyName, out JsonNode? jsonNode)
	{
		jsonNode = null;
		return false;
	}

	public bool TryGetPropertyValue(string propertyName, out JsonNode? jsonNode, out int index)
	{
		jsonNode = null;
		index = default;
		return false;
	}

	public override void WriteTo(Utf8JsonWriter writer, JsonSerializerOptions? options = null)
	{
	}

	private protected override JsonValueKind GetValueKindCore()
	{
		return JsonValueKind.Undefined;
	}

	internal JsonNode GetItem(string propertyName)
	{
		return null;
	}

	internal void SetItem(string propertyName, JsonNode value)
	{
	}

	private void DetachParent(JsonNode item)
	{
	}

	public void Add(string propertyName, JsonNode? value)
	{
	}

	public bool TryAdd(string propertyName, JsonNode? value)
	{
		return false;
	}

	public bool TryAdd(string propertyName, JsonNode? value, out int index)
	{
		index = default;
		return false;
	}

	public void Add(KeyValuePair<string, JsonNode?> property)
	{
	}

	public void Clear()
	{
	}

	public bool ContainsKey(string propertyName)
	{
		return false;
	}

	public bool Remove(string propertyName)
	{
		return false;
	}

	bool ICollection<KeyValuePair<string, JsonNode>>.Contains(KeyValuePair<string, JsonNode> item)
	{
		return false;
	}

	void ICollection<KeyValuePair<string, JsonNode>>.CopyTo(KeyValuePair<string, JsonNode>[] array, int index)
	{
	}

	public IEnumerator<KeyValuePair<string, JsonNode>> GetEnumerator()
	{
		return null;
	}

	bool ICollection<KeyValuePair<string, JsonNode>>.Remove(KeyValuePair<string, JsonNode> item)
	{
		return false;
	}

	bool IDictionary<string, JsonNode>.TryGetValue(string propertyName, out JsonNode jsonNode)
	{
		jsonNode = null;
		return false;
	}

	IEnumerator IEnumerable.GetEnumerator()
	{
		return null;
	}

	private OrderedDictionary<string, JsonNode> InitializeDictionary()
	{
		return null;
	}

	private static OrderedDictionary<string, JsonNode> CreateDictionary(JsonNodeOptions? options, int capacity = 0)
	{
		return null;
	}

	private void GetUnderlyingRepresentation(out OrderedDictionary<string, JsonNode> dictionary, out JsonElement? jsonElement)
	{
		dictionary = null;
		jsonElement = null;
	}

	public KeyValuePair<string, JsonNode> GetAt(int index)
	{
		return default;
	}

	public void SetAt(int index, string propertyName, JsonNode? value)
	{
	}

	public void SetAt(int index, JsonNode? value)
	{
	}

	public void Insert(int index, string propertyName, JsonNode? value)
	{
	}

	public void RemoveAt(int index)
	{
	}

	int IList<KeyValuePair<string, JsonNode>>.IndexOf(KeyValuePair<string, JsonNode> item)
	{
		return 0;
	}

	void IList<KeyValuePair<string, JsonNode>>.Insert(int index, KeyValuePair<string, JsonNode> item)
	{
	}

	void IList<KeyValuePair<string, JsonNode>>.RemoveAt(int index)
	{
	}
}
