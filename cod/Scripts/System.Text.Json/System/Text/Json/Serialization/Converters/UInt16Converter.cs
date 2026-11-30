namespace System.Text.Json.Serialization.Converters
{
	internal sealed class UInt16Converter : JsonPrimitiveConverter<ushort>
	{
		public override ushort Read(ref Utf8JsonReader reader, Type typeToConvert, JsonSerializerOptions options)
		{
			return 0;
		}

		public override void Write(Utf8JsonWriter writer, ushort value, JsonSerializerOptions options)
		{
		}

		internal override ushort ReadAsPropertyNameCore(ref Utf8JsonReader reader, Type typeToConvert, JsonSerializerOptions options)
		{
			return 0;
		}

		internal override void WriteAsPropertyNameCore(Utf8JsonWriter writer, ushort value, JsonSerializerOptions options, bool isWritingExtensionDataProperty)
		{
		}

		internal override ushort ReadNumberWithCustomHandling(ref Utf8JsonReader reader, JsonNumberHandling handling, JsonSerializerOptions options)
		{
			return 0;
		}

		internal override void WriteNumberWithCustomHandling(Utf8JsonWriter writer, ushort value, JsonNumberHandling handling)
		{
		}
	}
}
