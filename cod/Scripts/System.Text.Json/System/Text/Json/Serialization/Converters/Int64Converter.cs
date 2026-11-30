namespace System.Text.Json.Serialization.Converters
{
	internal sealed class Int64Converter : JsonPrimitiveConverter<long>
	{
		public override long Read(ref Utf8JsonReader reader, Type typeToConvert, JsonSerializerOptions options)
		{
			return 0L;
		}

		public override void Write(Utf8JsonWriter writer, long value, JsonSerializerOptions options)
		{
		}

		internal override long ReadAsPropertyNameCore(ref Utf8JsonReader reader, Type typeToConvert, JsonSerializerOptions options)
		{
			return 0L;
		}

		internal override void WriteAsPropertyNameCore(Utf8JsonWriter writer, long value, JsonSerializerOptions options, bool isWritingExtensionDataProperty)
		{
		}

		internal override long ReadNumberWithCustomHandling(ref Utf8JsonReader reader, JsonNumberHandling handling, JsonSerializerOptions options)
		{
			return 0L;
		}

		internal override void WriteNumberWithCustomHandling(Utf8JsonWriter writer, long value, JsonNumberHandling handling)
		{
		}
	}
}
