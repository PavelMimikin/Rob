using System.Collections.Concurrent;

namespace System.Text.Json.Serialization.Converters
{
	internal sealed class EnumConverter<T> : JsonPrimitiveConverter<T> where T : struct, Enum
	{
		private static readonly TypeCode s_enumTypeCode;

		private static readonly bool s_isSignedEnum;

		private const string ValueSeparator = ", ";

		private readonly EnumConverterOptions _converterOptions;

		private readonly JsonNamingPolicy _namingPolicy;

		private readonly ConcurrentDictionary<ulong, JsonEncodedText> _nameCacheForWriting;

		private readonly ConcurrentDictionary<string, T> _nameCacheForReading;

		private const int NameCacheSizeSoftLimit = 64;

		public override bool CanConvert(Type type)
		{
			return false;
		}

		public EnumConverter(EnumConverterOptions converterOptions, JsonSerializerOptions serializerOptions)
		{
		}

		public EnumConverter(EnumConverterOptions converterOptions, JsonNamingPolicy namingPolicy, JsonSerializerOptions serializerOptions)
		{
		}

		public override T Read(ref Utf8JsonReader reader, Type typeToConvert, JsonSerializerOptions options)
		{
			return default(T);
		}

		public override void Write(Utf8JsonWriter writer, T value, JsonSerializerOptions options)
		{
		}

		internal override T ReadAsPropertyNameCore(ref Utf8JsonReader reader, Type typeToConvert, JsonSerializerOptions options)
		{
			return default(T);
		}

		internal override void WriteAsPropertyNameCore(Utf8JsonWriter writer, T value, JsonSerializerOptions options, bool isWritingExtensionDataProperty)
		{
		}

		private static bool TryParseEnumCore(string enumString, JsonSerializerOptions _, out T value)
		{
			value = default(T);
			return false;
		}

		private T ReadEnumUsingNamingPolicy(string enumString)
		{
			return default(T);
		}

		private static ulong ConvertToUInt64(object value)
		{
			return 0uL;
		}

		private static bool IsValidIdentifier(string value)
		{
			return false;
		}

		private static string FormatJsonName(string value, JsonNamingPolicy namingPolicy)
		{
			return null;
		}

		private static string[] SplitFlagsEnum(string value)
		{
			return null;
		}
	}
}
