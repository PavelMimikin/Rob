using System.Runtime.CompilerServices;

namespace System.Text.Json.Serialization
{
	[NullableContext(1)]
	[Nullable(0)]
	internal sealed class JsonNumberEnumConverter<TEnum> : JsonConverterFactory where TEnum : struct, Enum
	{
		public override bool CanConvert(Type typeToConvert)
		{
			return false;
		}

		public override JsonConverter CreateConverter(Type typeToConvert, JsonSerializerOptions options)
		{
			return null;
		}
	}
}
