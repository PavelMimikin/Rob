namespace System.Text.Json.Serialization.Converters
{
	internal sealed class TimeSpanConverter : JsonPrimitiveConverter<TimeSpan>
	{
		private const int MinimumTimeSpanFormatLength = 8;

		private const int MaximumTimeSpanFormatLength = 26;

		private const int MaximumEscapedTimeSpanFormatLength = 156;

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
