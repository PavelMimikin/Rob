namespace System.Text.Json.Serialization.Converters
{
	internal sealed class JsonNodeConverterFactory : JsonConverterFactory
	{
		public override JsonConverter CreateConverter(Type typeToConvert, JsonSerializerOptions options)
		{
			return null;
		}

		public override bool CanConvert(Type typeToConvert)
		{
			return false;
		}
	}
}
