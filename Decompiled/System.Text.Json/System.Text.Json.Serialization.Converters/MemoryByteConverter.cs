namespace System.Text.Json.Serialization.Converters;

internal sealed class MemoryByteConverter : JsonConverter<Memory<byte>>
{
	public override bool HandleNull => false;

	public override Memory<byte> Read(ref Utf8JsonReader reader, Type typeToConvert, JsonSerializerOptions options)
	{
		return default;
	}

	public override void Write(Utf8JsonWriter writer, Memory<byte> value, JsonSerializerOptions options)
	{
	}
}
