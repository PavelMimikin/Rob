using System.Collections;
using System.Collections.Generic;
using System.Diagnostics;
using System.Diagnostics.CodeAnalysis;

namespace System.Text.Json.Nodes;

[DebuggerDisplay("JsonArray[{List.Count}]")]
[DebuggerTypeProxy(typeof(DebugView))]
public sealed class JsonArray : JsonNode, IList<JsonNode>, ICollection<JsonNode>, IEnumerable<JsonNode>, IEnumerable
{
	[ExcludeFromCodeCoverage]
	private sealed class DebugView
	{
	}

	private JsonElement? _jsonElement;

	private List<JsonNode?>? _list;

	private List<JsonNode?> List => null;

	public int Count => 0;

	bool ICollection<JsonNode>.IsReadOnly => false;

	public JsonArray(JsonNodeOptions options, params ReadOnlySpan<JsonNode?> items)
	{
	}

	private protected override JsonValueKind GetValueKindCore()
	{
		return JsonValueKind.Undefined;
	}

	private void InitializeFromSpan(ReadOnlySpan<JsonNode?> items)
	{
	}

	internal JsonArray(JsonElement element, JsonNodeOptions? options = null)
	{
	}

	private protected override JsonNode? GetItem(int index)
	{
		return null;
	}

	private protected override void SetItem(int index, JsonNode? value)
	{
	}

	public override void WriteTo(Utf8JsonWriter writer, JsonSerializerOptions? options = null)
	{
	}

	private List<JsonNode?>? InitializeList()
	{
		return null;
	}

	private void GetUnderlyingRepresentation(out List<JsonNode?>? list, out JsonElement? jsonElement)
	{
		list = null;
		jsonElement = null;
	}

	public void Add(JsonNode? item)
	{
	}

	public void Clear()
	{
	}

	public bool Contains(JsonNode? item)
	{
		return false;
	}

	public int IndexOf(JsonNode? item)
	{
		return 0;
	}

	public void Insert(int index, JsonNode? item)
	{
	}

	public bool Remove(JsonNode? item)
	{
		return false;
	}

	public void RemoveAt(int index)
	{
	}

	void ICollection<JsonNode>.CopyTo(JsonNode?[]? array, int index)
	{
	}

	public IEnumerator<JsonNode?>? GetEnumerator()
	{
		return null;
	}

	IEnumerator? IEnumerable.GetEnumerator()
	{
		return null;
	}

	private static void DetachParent(JsonNode? item)
	{
	}
}
