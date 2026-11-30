using System.Runtime.CompilerServices;

namespace System.Text.Json.Serialization.Metadata
{
	[IsReadOnly]
	internal struct PropertyRef
	{
		public readonly ulong Key;

		public readonly JsonPropertyInfo Info;

		public readonly byte[] NameFromJson;

		public PropertyRef(ulong key, JsonPropertyInfo info, byte[] nameFromJson)
		{
			Key = 0uL;
			Info = null;
			NameFromJson = null;
		}
	}
}
