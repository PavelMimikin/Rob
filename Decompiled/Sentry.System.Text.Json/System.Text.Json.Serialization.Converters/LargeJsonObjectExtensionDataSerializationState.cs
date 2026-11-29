using System.Collections.Generic;
using System.Text.Json.Nodes;

namespace System.Text.Json.Serialization.Converters;

internal sealed class LargeJsonObjectExtensionDataSerializationState
{
	public const int LargeObjectThreshold = 25;

	private readonly Dictionary<string, JsonNode> _tempDictionary;

	public JsonObject Destination { get; }

	public LargeJsonObjectExtensionDataSerializationState(JsonObject destination)
	{
	}

	public void AddProperty(string key, JsonNode value)
	{
	}

	public void Complete()
	{
	}
}
