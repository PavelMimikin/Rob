namespace System.Text.Json.Serialization.Converters
{
	internal sealed class Int16Converter : JsonPrimitiveConverter<short>
	{
		public override short Read(ref Utf8JsonReader reader, Type typeToConvert, JsonSerializerOptions options)
		{
			return 0;
		}

		public override void Write(Utf8JsonWriter writer, short value, JsonSerializerOptions options)
		{
		}

		internal override short ReadAsPropertyNameCore(ref Utf8JsonReader reader, Type typeToConvert, JsonSerializerOptions options)
		{
			return 0;
		}

		internal override void WriteAsPropertyNameCore(Utf8JsonWriter writer, short value, JsonSerializerOptions options, bool isWritingExtensionDataProperty)
		{
		}

		internal override short ReadNumberWithCustomHandling(ref Utf8JsonReader reader, JsonNumberHandling handling, JsonSerializerOptions options)
		{
			return 0;
		}

		internal override void WriteNumberWithCustomHandling(Utf8JsonWriter writer, short value, JsonNumberHandling handling)
		{
		}
	}
}
