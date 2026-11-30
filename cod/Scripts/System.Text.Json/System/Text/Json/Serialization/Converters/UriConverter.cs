namespace System.Text.Json.Serialization.Converters
{
	internal sealed class UriConverter : JsonPrimitiveConverter<Uri>
	{
		public override Uri Read(ref Utf8JsonReader reader, Type typeToConvert, JsonSerializerOptions options)
		{
			return null;
		}

		public override void Write(Utf8JsonWriter writer, Uri value, JsonSerializerOptions options)
		{
		}

		internal override Uri ReadAsPropertyNameCore(ref Utf8JsonReader reader, Type typeToConvert, JsonSerializerOptions options)
		{
			return null;
		}

		private static Uri ReadCore(ref Utf8JsonReader reader)
		{
			return null;
		}

		internal override void WriteAsPropertyNameCore(Utf8JsonWriter writer, Uri value, JsonSerializerOptions options, bool isWritingExtensionDataProperty)
		{
		}
	}
}
