namespace System.Text.Json.Serialization.Metadata;

internal readonly struct PropertyRef(ulong key, JsonPropertyInfo info, byte[] nameFromJson)
{
	public readonly ulong Key = 0uL;

	public readonly JsonPropertyInfo Info = null;

	public readonly byte[] NameFromJson = null;
}
