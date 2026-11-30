using System.Collections.Generic;
using System.Runtime.CompilerServices;
using System.Text.Json.Nodes;

namespace System.Text.Json.Serialization.Converters
{
	internal sealed class LargeJsonObjectExtensionDataSerializationState
	{
		public const int LargeObjectThreshold = 25;

		private readonly Dictionary<string, JsonNode> _tempDictionary;

		[CompilerGenerated]
		private readonly JsonObject _003CDestination_003Ek__BackingField;

		public JsonObject Destination
		{
			[CompilerGenerated]
			get
			{
				return _003CDestination_003Ek__BackingField;
			}
		}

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
}
