namespace System.Text.Json.Serialization.Converters
{
	internal sealed class VersionConverter : JsonPrimitiveConverter<Version>
	{
		public override Version Read(ref Utf8JsonReader reader, Type typeToConvert, JsonSerializerOptions options)
		{
			return null;
		}

		private static Version ReadCore(ref Utf8JsonReader reader)
		{
			return null;
		}

		public override void Write(Utf8JsonWriter writer, Version value, JsonSerializerOptions options)
		{
		}

		internal override Version ReadAsPropertyNameCore(ref Utf8JsonReader reader, Type typeToConvert, JsonSerializerOptions options)
		{
			return null;
		}

		internal override void WriteAsPropertyNameCore(Utf8JsonWriter writer, Version value, JsonSerializerOptions options, bool isWritingExtensionDataProperty)
		{
		}
	}
}
