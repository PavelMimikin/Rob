namespace System.Text.Json.Serialization.Converters
{
	internal sealed class ByteConverter : JsonPrimitiveConverter<byte>
	{
		public override byte Read(ref Utf8JsonReader reader, Type typeToConvert, JsonSerializerOptions options)
		{
			return 0;
		}

		public override void Write(Utf8JsonWriter writer, byte value, JsonSerializerOptions options)
		{
		}

		internal override byte ReadAsPropertyNameCore(ref Utf8JsonReader reader, Type typeToConvert, JsonSerializerOptions options)
		{
			return 0;
		}

		internal override void WriteAsPropertyNameCore(Utf8JsonWriter writer, byte value, JsonSerializerOptions options, bool isWritingExtensionDataProperty)
		{
		}

		internal override byte ReadNumberWithCustomHandling(ref Utf8JsonReader reader, JsonNumberHandling handling, JsonSerializerOptions options)
		{
			return 0;
		}

		internal override void WriteNumberWithCustomHandling(Utf8JsonWriter writer, byte value, JsonNumberHandling handling)
		{
		}
	}
}
