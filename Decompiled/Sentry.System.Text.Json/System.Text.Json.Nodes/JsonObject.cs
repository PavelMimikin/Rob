using System.Collections;
using System.Collections.Generic;
using System.Diagnostics;
using System.Diagnostics.CodeAnalysis;

namespace System.Text.Json.Nodes;

[DebuggerDisplay("JsonObject[{Count}]")]
[DebuggerTypeProxy(typeof(DebugView))]
internal sealed class JsonObject : JsonNode, IDictionary<string, JsonNode>, ICollection<KeyValuePair<string, JsonNode>>, IEnumerable<KeyValuePair<string, JsonNode>>, IEnumerable
{
	[ExcludeFromCodeCoverage]
	private sealed class DebugView
	{
		[DebuggerDisplay("{Display,nq}")]
		private struct DebugViewProperty
		{
			[DebuggerBrowsable(DebuggerBrowsableState.RootHidden)]
			public JsonNode Value;

			[DebuggerBrowsable(DebuggerBrowsableState.Never)]
			public string PropertyName;

			[DebuggerBrowsable(DebuggerBrowsableState.Never)]
			public string Display => null;
		}

		[DebuggerBrowsable(DebuggerBrowsableState.Never)]
		private readonly JsonObject _node;

		public string Json => null;

		public string Path => null;

		[DebuggerBrowsable(DebuggerBrowsableState.RootHidden)]
		private DebugViewProperty[] Items => null;

		public DebugView(JsonObject node)
		{
		}
	}

	private JsonElement? _jsonElement;

	private JsonPropertyDictionary<JsonNode> _dictionary;

	internal JsonPropertyDictionary<JsonNode?> Dictionary => null;

	public int Count => 0;

	ICollection<string> IDictionary<string, JsonNode>.Keys => null;

	ICollection<JsonNode?> IDictionary<string, JsonNode>.Values => null;

	bool ICollection<KeyValuePair<string, JsonNode>>.IsReadOnly => false;

	public JsonObject(JsonNodeOptions? options = null)
	{
	}

	public JsonObject(IEnumerable<KeyValuePair<string, JsonNode?>> properties, JsonNodeOptions? options = null)
	{
	}

	public static JsonObject? Create(JsonElement element, JsonNodeOptions? options = null)
	{
		return null;
	}

	internal JsonObject(JsonElement element, JsonNodeOptions? options = null)
	{
	}

	internal override JsonNode DeepCloneCore()
	{
		return null;
	}

	internal string GetPropertyName(JsonNode node)
	{
		return null;
	}

	public bool TryGetPropertyValue(string propertyName, out JsonNode? jsonNode)
	{
		jsonNode = null;
		return false;
	}

	public override void WriteTo(Utf8JsonWriter writer, JsonSerializerOptions? options = null)
	{
	}

	internal override JsonValueKind GetValueKindCore()
	{
		return JsonValueKind.Undefined;
	}

	internal override bool DeepEqualsCore(JsonNode node)
	{
		return false;
	}

	internal JsonNode GetItem(string propertyName)
	{
		return null;
	}

	internal override void GetPath(List<string> path, JsonNode child)
	{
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

	private JsonPropertyDictionary<JsonNode> InitializeDictionary()
	{
		return null;
	}

	private void GetUnderlyingRepresentation(out JsonPropertyDictionary<JsonNode> dictionary, out JsonElement? jsonElement)
	{
		dictionary = null;
		jsonElement = null;
	}
}
