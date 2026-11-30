namespace System.Text.Json.Serialization
{
	internal abstract class JsonResumableConverter<T> : JsonConverter<T>
	{
		public override bool HandleNull
		{
			get
			{
				return false;
			}
		}

		public sealed override T Read(ref Utf8JsonReader reader, Type typeToConvert, JsonSerializerOptions options)
		{
			return default(T);
		}

		public sealed override void Write(Utf8JsonWriter writer, T value, JsonSerializerOptions options)
		{
		}
	}
}
