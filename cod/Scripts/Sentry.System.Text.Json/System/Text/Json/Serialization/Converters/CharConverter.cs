namespace System.Text.Json.Serialization.Converters
{
	internal sealed class CharConverter : JsonPrimitiveConverter<char>
	{
		private const int MaxEscapedCharacterLength = 6;

		public override char Read(ref Utf8JsonReader reader, Type typeToConvert, JsonSerializerOptions options)
		{
			return '\0';
		}

		public override void Write(Utf8JsonWriter writer, char value, JsonSerializerOptions options)
		{
		}

		internal override char ReadAsPropertyNameCore(ref Utf8JsonReader reader, Type typeToConvert, JsonSerializerOptions options)
		{
			return '\0';
		}

		internal override void WriteAsPropertyNameCore(Utf8JsonWriter writer, char value, JsonSerializerOptions options, bool isWritingExtensionDataProperty)
		{
		}
	}
}
