namespace System.Text.Json.Serialization.Metadata;

internal readonly struct ParameterRef(ulong key, JsonParameterInfo info, byte[] nameFromJson)
{
	public readonly ulong Key = 0uL;

	public readonly JsonParameterInfo Info = null;

	public readonly byte[] NameFromJson = null;
}
