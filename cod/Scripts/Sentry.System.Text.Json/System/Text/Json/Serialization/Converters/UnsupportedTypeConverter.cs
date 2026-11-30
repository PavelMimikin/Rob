namespace System.Text.Json.Serialization.Converters
{
	internal sealed class UnsupportedTypeConverter<T> : JsonConverter<T>
	{
		private readonly string _errorMessage;

		public string ErrorMessage
		{
			get
			{
				return null;
			}
		}

		public UnsupportedTypeConverter(string errorMessage = null)
		{
		}

		public override T Read(ref Utf8JsonReader reader, Type typeToConvert, JsonSerializerOptions options)
		{
			return default(T);
		}

		public override void Write(Utf8JsonWriter writer, T value, JsonSerializerOptions options)
		{
		}
	}
}
