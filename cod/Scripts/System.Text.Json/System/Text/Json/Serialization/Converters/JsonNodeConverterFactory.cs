namespace System.Text.Json.Serialization.Converters
{
	internal sealed class JsonNodeConverterFactory : JsonConverterFactory
	{
		private static readonly JsonArrayConverter s_arrayConverter;

		private static readonly JsonObjectConverter s_objectConverter;

		private static readonly JsonValueConverter s_valueConverter;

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
