using System.Diagnostics.CodeAnalysis;

namespace System.Text.Json.Serialization.Converters
{
	internal abstract class JsonPrimitiveConverter<T> : JsonConverter<T>
	{
		public sealed override void WriteAsPropertyName(Utf8JsonWriter writer, [DisallowNull] T value, JsonSerializerOptions options)
		{
		}

		public sealed override T ReadAsPropertyName(ref Utf8JsonReader reader, Type typeToConvert, JsonSerializerOptions options)
		{
			return default(T);
		}
	}
}
