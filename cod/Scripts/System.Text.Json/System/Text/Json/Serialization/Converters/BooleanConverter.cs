namespace System.Text.Json.Serialization.Converters
{
	internal sealed class BooleanConverter : JsonPrimitiveConverter<bool>
	{
		public override bool Read(ref Utf8JsonReader reader, Type typeToConvert, JsonSerializerOptions options)
		{
			return false;
		}

		public override void Write(Utf8JsonWriter writer, bool value, JsonSerializerOptions options)
		{
		}

		internal override bool ReadAsPropertyNameCore(ref Utf8JsonReader reader, Type typeToConvert, JsonSerializerOptions options)
		{
			return false;
		}

		internal override void WriteAsPropertyNameCore(Utf8JsonWriter writer, bool value, JsonSerializerOptions options, bool isWritingExtensionDataProperty)
		{
		}
	}
}
