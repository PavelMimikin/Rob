namespace System.Text.Json.Serialization.Converters
{
	internal sealed class TimeSpanConverter : JsonPrimitiveConverter<TimeSpan>
	{
		public override TimeSpan Read(ref Utf8JsonReader reader, Type typeToConvert, JsonSerializerOptions options)
		{
			return default(TimeSpan);
		}

		internal override TimeSpan ReadAsPropertyNameCore(ref Utf8JsonReader reader, Type typeToConvert, JsonSerializerOptions options)
		{
			return default(TimeSpan);
		}

		private static TimeSpan ReadCore(ref Utf8JsonReader reader)
		{
			return default(TimeSpan);
		}

		public override void Write(Utf8JsonWriter writer, TimeSpan value, JsonSerializerOptions options)
		{
		}

		internal override void WriteAsPropertyNameCore(Utf8JsonWriter writer, TimeSpan value, JsonSerializerOptions options, bool isWritingExtensionDataProperty)
		{
		}
	}
}
