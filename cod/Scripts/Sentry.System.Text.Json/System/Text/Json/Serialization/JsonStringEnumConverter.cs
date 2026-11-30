using System.Diagnostics.CodeAnalysis;
using System.Runtime.CompilerServices;
using System.Text.Json.Serialization.Converters;

namespace System.Text.Json.Serialization
{
	[NullableContext(1)]
	[Nullable(0)]
	internal class JsonStringEnumConverter<TEnum> : JsonConverterFactory where TEnum : struct, Enum
	{
		private readonly JsonNamingPolicy _namingPolicy;

		private readonly EnumConverterOptions _converterOptions;

		public JsonStringEnumConverter()
		{
		}

		[NullableContext(2)]
		public JsonStringEnumConverter(JsonNamingPolicy namingPolicy = null, bool allowIntegerValues = true)
		{
		}

		public sealed override bool CanConvert(Type typeToConvert)
		{
			return false;
		}

		public sealed override JsonConverter CreateConverter(Type typeToConvert, JsonSerializerOptions options)
		{
			return null;
		}
	}
	[NullableContext(1)]
	[Nullable(0)]
	[RequiresDynamicCode("JsonStringEnumConverter cannot be statically analyzed and requires runtime code generation. Applications should use the generic JsonStringEnumConverter<TEnum> instead.")]
	internal class JsonStringEnumConverter : JsonConverterFactory
	{
		private readonly JsonNamingPolicy _namingPolicy;

		private readonly EnumConverterOptions _converterOptions;

		public JsonStringEnumConverter()
		{
		}

		[NullableContext(2)]
		public JsonStringEnumConverter(JsonNamingPolicy namingPolicy = null, bool allowIntegerValues = true)
		{
		}

		public sealed override bool CanConvert(Type typeToConvert)
		{
			return false;
		}

		public sealed override JsonConverter CreateConverter(Type typeToConvert, JsonSerializerOptions options)
		{
			return null;
		}
	}
}
