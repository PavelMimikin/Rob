namespace System.Text.Json.Serialization.Converters
{
	internal sealed class DoubleConverter : JsonPrimitiveConverter<double>
	{
		public override double Read(ref Utf8JsonReader reader, Type typeToConvert, JsonSerializerOptions options)
		{
			return 0.0;
		}

		public override void Write(Utf8JsonWriter writer, double value, JsonSerializerOptions options)
		{
		}

		internal override double ReadAsPropertyNameCore(ref Utf8JsonReader reader, Type typeToConvert, JsonSerializerOptions options)
		{
			return 0.0;
		}

		internal override void WriteAsPropertyNameCore(Utf8JsonWriter writer, double value, JsonSerializerOptions options, bool isWritingExtensionDataProperty)
		{
		}

		internal override double ReadNumberWithCustomHandling(ref Utf8JsonReader reader, JsonNumberHandling handling, JsonSerializerOptions options)
		{
			return 0.0;
		}

		internal override void WriteNumberWithCustomHandling(Utf8JsonWriter writer, double value, JsonNumberHandling handling)
		{
		}
	}
}
