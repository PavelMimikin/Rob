using System.Collections.Concurrent;
using System.Collections.Generic;

namespace System.Text.Json.Serialization.Converters;

internal sealed class EnumConverter<T> : JsonPrimitiveConverter<T> where T : struct, Enum
{
	private sealed class EnumFieldInfo
	{
		private List<EnumFieldInfo> _conflictingFields;

		public EnumFieldNameKind Kind { get; }

		public ulong Key { get; }

		public string OriginalName { get; }

		public string JsonName { get; }

		public EnumFieldInfo(ulong key, EnumFieldNameKind kind, string originalName, string jsonName)
		{
		}

		public void AppendConflictingField(EnumFieldInfo other)
		{
		}

		public EnumFieldInfo GetMatchingField(ReadOnlySpan<char> input)
		{
			return null;
		}
	}

	private enum EnumFieldNameKind
	{
		Default,
		NamingPolicy,
		Attribute
	}

	private static readonly TypeCode s_enumTypeCode;

	private static readonly bool s_isSignedEnum;

	private static readonly bool s_isFlagsEnum;

	private readonly EnumConverterOptions _converterOptions;

	private readonly JsonNamingPolicy _namingPolicy;

	private readonly EnumFieldInfo[] _enumFieldInfo;

	private readonly Dictionary<string, EnumFieldInfo> _enumFieldInfoIndex;

	private readonly ConcurrentDictionary<ulong, JsonEncodedText> _nameCacheForWriting;

	private readonly ConcurrentDictionary<string, ulong> _nameCacheForReading;

	public EnumConverter(EnumConverterOptions converterOptions, JsonNamingPolicy namingPolicy, JsonSerializerOptions options)
	{
	}

	public override T Read(ref Utf8JsonReader reader, Type typeToConvert, JsonSerializerOptions options)
	{
		return default;
	}

	public override void Write(Utf8JsonWriter writer, T value, JsonSerializerOptions options)
	{
	}

	internal override T ReadAsPropertyNameCore(ref Utf8JsonReader reader, Type typeToConvert, JsonSerializerOptions options)
	{
		return default;
	}

	internal override void WriteAsPropertyNameCore(Utf8JsonWriter writer, T value, JsonSerializerOptions options, bool isWritingExtensionDataProperty)
	{
	}

	private bool TryParseEnumFromString(ref Utf8JsonReader reader, out T result)
	{
		result = default;
		return false;
	}

	private bool TryParseNamedEnum(string source, out T result)
	{
		result = default;
		return false;
	}

	private static ulong ConvertToUInt64(T value)
	{
		return 0uL;
	}

	private static long ConvertToInt64(T value)
	{
		return 0L;
	}

	private static T ConvertFromUInt64(ulong value)
	{
		return default;
	}

	private string FormatEnumAsString(ulong key, T value, JsonNamingPolicy dictionaryKeyPolicy)
	{
		return null;
	}

	private bool IsDefinedValueOrCombinationOfValues(ulong key)
	{
		return false;
	}

	private static EnumFieldInfo[] ResolveEnumFields(JsonNamingPolicy namingPolicy)
	{
		return null;
	}

	private static string ResolveAndValidateJsonName(string name, JsonNamingPolicy namingPolicy, EnumFieldNameKind kind)
	{
		return null;
	}

	private static EnumFieldInfo[] TopologicalSortEnumFields(EnumFieldInfo[] enumFields)
	{
		return null;
	}

	private static int PopCount(ulong value)
	{
		return 0;
	}
}
