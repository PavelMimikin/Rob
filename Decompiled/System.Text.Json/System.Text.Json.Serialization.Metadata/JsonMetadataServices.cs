using System.Collections.Generic;
using System.ComponentModel;

namespace System.Text.Json.Serialization.Metadata;

[EditorBrowsable(EditorBrowsableState.Never)]
public static class JsonMetadataServices
{
	private static JsonConverter<bool> s_booleanConverter;

	private static JsonConverter<byte[]> s_byteArrayConverter;

	private static JsonConverter<byte> s_byteConverter;

	private static JsonConverter<char> s_charConverter;

	private static JsonConverter<DateTime> s_dateTimeConverter;

	private static JsonConverter<DateTimeOffset> s_dateTimeOffsetConverter;

	private static JsonConverter<decimal> s_decimalConverter;

	private static JsonConverter<double> s_doubleConverter;

	private static JsonConverter<Guid> s_guidConverter;

	private static JsonConverter<short> s_int16Converter;

	private static JsonConverter<int> s_int32Converter;

	private static JsonConverter<long> s_int64Converter;

	private static JsonConverter<JsonElement> s_jsonElementConverter;

	private static JsonConverter<JsonDocument> s_jsonDocumentConverter;

	private static JsonConverter<Memory<byte>> s_memoryByteConverter;

	private static JsonConverter<ReadOnlyMemory<byte>> s_readOnlyMemoryByteConverter;

	private static JsonConverter<object> s_objectConverter;

	private static JsonConverter<float> s_singleConverter;

	private static JsonConverter<sbyte> s_sbyteConverter;

	private static JsonConverter<string> s_stringConverter;

	private static JsonConverter<TimeSpan> s_timeSpanConverter;

	private static JsonConverter<ushort> s_uint16Converter;

	private static JsonConverter<uint> s_uint32Converter;

	private static JsonConverter<ulong> s_uint64Converter;

	private static JsonConverter<Uri> s_uriConverter;

	private static JsonConverter<Version> s_versionConverter;

	public static JsonConverter<bool> BooleanConverter => null;

	public static JsonConverter<byte[]?> ByteArrayConverter => null;

	public static JsonConverter<byte> ByteConverter => null;

	public static JsonConverter<char> CharConverter => null;

	public static JsonConverter<DateTime> DateTimeConverter => null;

	public static JsonConverter<DateTimeOffset> DateTimeOffsetConverter => null;

	public static JsonConverter<decimal> DecimalConverter => null;

	public static JsonConverter<double> DoubleConverter => null;

	public static JsonConverter<Guid> GuidConverter => null;

	public static JsonConverter<short> Int16Converter => null;

	public static JsonConverter<int> Int32Converter => null;

	public static JsonConverter<long> Int64Converter => null;

	public static JsonConverter<JsonElement> JsonElementConverter => null;

	public static JsonConverter<JsonDocument?> JsonDocumentConverter => null;

	public static JsonConverter<Memory<byte>> MemoryByteConverter => null;

	public static JsonConverter<ReadOnlyMemory<byte>> ReadOnlyMemoryByteConverter => null;

	public static JsonConverter<object?> ObjectConverter => null;

	public static JsonConverter<float> SingleConverter => null;

	[CLSCompliant(false)]
	public static JsonConverter<sbyte> SByteConverter => null;

	public static JsonConverter<string?> StringConverter => null;

	public static JsonConverter<TimeSpan> TimeSpanConverter => null;

	[CLSCompliant(false)]
	public static JsonConverter<ushort> UInt16Converter => null;

	[CLSCompliant(false)]
	public static JsonConverter<uint> UInt32Converter => null;

	[CLSCompliant(false)]
	public static JsonConverter<ulong> UInt64Converter => null;

	public static JsonConverter<Uri?> UriConverter => null;

	public static JsonConverter<Version?> VersionConverter => null;

	public static JsonTypeInfo<TCollection> CreateListInfo<TCollection, TElement>(JsonSerializerOptions options, JsonCollectionInfoValues<TCollection> collectionInfo) where TCollection : notnull, List<TElement> where TElement : notnull
	{
		return null;
	}

	public static JsonTypeInfo<TCollection> CreateDictionaryInfo<TCollection, TKey, TValue>(JsonSerializerOptions options, JsonCollectionInfoValues<TCollection> collectionInfo) where TCollection : notnull, Dictionary<TKey, TValue> where TKey : notnull where TValue : notnull
	{
		return null;
	}

	public static JsonConverter<T> GetEnumConverter<T>(JsonSerializerOptions options) where T : struct, Enum
	{
		return null;
	}

	public static JsonConverter<T?> GetNullableConverter<T>(JsonSerializerOptions options) where T : struct
	{
		return null;
	}

	internal static JsonConverter<T> GetTypedConverter<T>(JsonConverter converter) where T : notnull
	{
		return null;
	}

	private static JsonTypeInfo<T> CreateCore<T>(JsonConverter converter, JsonSerializerOptions options) where T : notnull
	{
		return null;
	}

	private static JsonTypeInfo<T> CreateCore<T>(JsonSerializerOptions options, JsonObjectInfoValues<T> objectInfo) where T : notnull
	{
		return null;
	}

	private static JsonTypeInfo<T> CreateCore<T>(JsonSerializerOptions options, JsonCollectionInfoValues<T> collectionInfo, JsonConverter<T> converter, object createObjectWithArgs = null, object addFunc = null) where T : notnull
	{
		return null;
	}

	private static JsonConverter<T> GetConverter<T>(JsonObjectInfoValues<T> objectInfo) where T : notnull
	{
		return null;
	}

	private static void PopulateParameterInfoValues(JsonTypeInfo typeInfo, Func<JsonParameterInfoValues[]> paramFactory)
	{
	}

	internal static void PopulateProperties(JsonTypeInfo typeInfo, JsonTypeInfo.JsonPropertyInfoList propertyList, Func<JsonSerializerContext, JsonPropertyInfo[]> propInitFunc)
	{
	}

	private static JsonPropertyInfo<T> CreatePropertyInfoCore<T>(JsonPropertyInfoValues<T> propertyInfoValues, JsonSerializerOptions options) where T : notnull
	{
		return null;
	}

	private static void DeterminePropertyName(JsonPropertyInfo propertyInfo, string declaredPropertyName, string declaredJsonPropertyName)
	{
	}

	public static JsonPropertyInfo CreatePropertyInfo<T>(JsonSerializerOptions options, JsonPropertyInfoValues<T> propertyInfo) where T : notnull
	{
		return null;
	}

	public static JsonTypeInfo<T> CreateObjectInfo<T>(JsonSerializerOptions options, JsonObjectInfoValues<T> objectInfo) where T : notnull
	{
		return null;
	}

	public static JsonTypeInfo<T> CreateValueInfo<T>(JsonSerializerOptions options, JsonConverter converter) where T : notnull
	{
		return null;
	}
}
