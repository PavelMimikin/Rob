using System.Runtime.CompilerServices;

namespace System.Text.Json.Serialization.Metadata
{
	[IsReadOnly]
	internal struct ParameterRef
	{
		public readonly ulong Key;

		public readonly JsonParameterInfo Info;

		public readonly byte[] NameFromJson;

		public ParameterRef(ulong key, JsonParameterInfo info, byte[] nameFromJson)
		{
			Key = 0uL;
			Info = null;
			NameFromJson = null;
		}
	}
}
