namespace System.Text.Json.Serialization.Converters
{
	internal sealed class SingleConverter : JsonPrimitiveConverter<float>
	{
		public override float Read(ref Utf8JsonReader reader, Type typeToConvert, JsonSerializerOptions options)
		{
			return 0f;
		}

		public override void Write(Utf8JsonWriter writer, float value, JsonSerializerOptions options)
		{
		}

		internal override float ReadAsPropertyNameCore(ref Utf8JsonReader reader, Type typeToConvert, JsonSerializerOptions options)
		{
			return 0f;
		}

		internal override void WriteAsPropertyNameCore(Utf8JsonWriter writer, float value, JsonSerializerOptions options, bool isWritingExtensionDataProperty)
		{
		}

		internal override float ReadNumberWithCustomHandling(ref Utf8JsonReader reader, JsonNumberHandling handling, JsonSerializerOptions options)
		{
			return 0f;
		}

		internal override void WriteNumberWithCustomHandling(Utf8JsonWriter writer, float value, JsonNumberHandling handling)
		{
		}
	}
}
