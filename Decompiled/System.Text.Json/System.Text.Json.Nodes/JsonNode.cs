namespace System.Text.Json.Nodes;

public abstract class JsonNode
{
	private protected static readonly JsonSerializerOptions s_defaultOptions;

	private JsonNode _parent;

	private JsonNodeOptions? _options;

	public JsonNodeOptions? Options => null;

	public JsonNode? Parent
	{
		get
		{
			return null;
		}
		internal set
		{
		}
	}

	public JsonNode? this[int index]
	{
		get
		{
			return null;
		}
		set
		{
		}
	}

	public JsonNode? this[string propertyName]
	{
		get
		{
			return null;
		}
		set
		{
		}
	}

	internal JsonNode(JsonNodeOptions? options = null)
	{
	}

	public JsonObject AsObject()
	{
		return null;
	}

	public virtual T GetValue<T>() where T : notnull
	{
		return default;
	}

	private protected virtual JsonNode GetItem(int index)
	{
		return null;
	}

	private protected virtual void SetItem(int index, JsonNode node)
	{
	}

	public JsonValueKind GetValueKind()
	{
		return JsonValueKind.Undefined;
	}

	private protected abstract JsonValueKind GetValueKindCore();

	internal void AssignParent(JsonNode parent)
	{
	}

	public override string ToString()
	{
		return null;
	}

	public abstract void WriteTo(Utf8JsonWriter writer, JsonSerializerOptions? options = null);
}
