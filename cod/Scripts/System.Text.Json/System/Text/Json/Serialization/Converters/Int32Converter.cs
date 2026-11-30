namespace System.Text.Json.Serialization.Converters
{
	internal sealed class Int32Converter : JsonPrimitiveConverter<int>
	{
		public override int Read(ref Utf8JsonReader reader, Type typeToConvert, JsonSerializerOptions options)
		{
			return 0;
		}

		public override void Write(Utf8JsonWriter writer, int value, JsonSerializerOptions options)
		{
		}

		internal override int ReadAsPropertyNameCore(ref Utf8JsonReader reader, Type typeToConvert, JsonSerializerOptions options)
		{
			return 0;
		}

		internal override void WriteAsPropertyNameCore(Utf8JsonWriter writer, int value, JsonSerializerOptions options, bool isWritingExtensionDataProperty)
		{
		}

		internal override int ReadNumberWithCustomHandling(ref Utf8JsonReader reader, JsonNumberHandling handling, JsonSerializerOptions options)
		{
			return 0;
		}

		internal override void WriteNumberWithCustomHandling(Utf8JsonWriter writer, int value, JsonNumberHandling handling)
		{
		}
	}
}
