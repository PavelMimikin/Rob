namespace System.Text.Json.Serialization.Converters
{
	internal sealed class SByteConverter : JsonPrimitiveConverter<sbyte>
	{
		public override sbyte Read(ref Utf8JsonReader reader, Type typeToConvert, JsonSerializerOptions options)
		{
			return 0;
		}

		public override void Write(Utf8JsonWriter writer, sbyte value, JsonSerializerOptions options)
		{
		}

		internal override sbyte ReadAsPropertyNameCore(ref Utf8JsonReader reader, Type typeToConvert, JsonSerializerOptions options)
		{
			return 0;
		}

		internal override void WriteAsPropertyNameCore(Utf8JsonWriter writer, sbyte value, JsonSerializerOptions options, bool isWritingExtensionDataProperty)
		{
		}

		internal override sbyte ReadNumberWithCustomHandling(ref Utf8JsonReader reader, JsonNumberHandling handling, JsonSerializerOptions options)
		{
			return 0;
		}

		internal override void WriteNumberWithCustomHandling(Utf8JsonWriter writer, sbyte value, JsonNumberHandling handling)
		{
		}
	}
}
