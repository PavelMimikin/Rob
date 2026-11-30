using System.Collections;
using System.Collections.Concurrent;
using System.Collections.Generic;
using System.ComponentModel;
using System.Runtime.CompilerServices;
using System.Text.Json.Nodes;

namespace System.Text.Json.Serialization.Metadata
{
	[NullableContext(1)]
	[Nullable(0)]
	[EditorBrowsable(EditorBrowsableState.Never)]
	internal static class JsonMetadataServices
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

		private static JsonConverter<JsonArray> s_jsonArrayConverter;

		private static JsonConverter<JsonElement> s_jsonElementConverter;

		private static JsonConverter<JsonNode> s_jsonNodeConverter;

		private static JsonConverter<JsonObject> s_jsonObjectConverter;

		private static JsonConverter<JsonValue> s_jsonValueConverter;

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

		public static JsonConverter<bool> BooleanConverter
		{
			get
			{
				return null;
			}
		}

		[Nullable(new byte[] { 1, 2 })]
		public static JsonConverter<byte[]> ByteArrayConverter
		{
			get
			{
				return null;
			}
		}

		public static JsonConverter<byte> ByteConverter
		{
			get
			{
				return null;
			}
		}

		public static JsonConverter<char> CharConverter
		{
			get
			{
				return null;
			}
		}

		public static JsonConverter<DateTime> DateTimeConverter
		{
			get
			{
				return null;
			}
		}

		public static JsonConverter<DateTimeOffset> DateTimeOffsetConverter
		{
			get
			{
				return null;
			}
		}

		public static JsonConverter<decimal> DecimalConverter
		{
			get
			{
				return null;
			}
		}

		public static JsonConverter<double> DoubleConverter
		{
			get
			{
				return null;
			}
		}

		public static JsonConverter<Guid> GuidConverter
		{
			get
			{
				return null;
			}
		}

		public static JsonConverter<short> Int16Converter
		{
			get
			{
				return null;
			}
		}

		public static JsonConverter<int> Int32Converter
		{
			get
			{
				return null;
			}
		}

		public static JsonConverter<long> Int64Converter
		{
			get
			{
				return null;
			}
		}

		[Nullable(new byte[] { 1, 2 })]
		public static JsonConverter<JsonArray> JsonArrayConverter
		{
			get
			{
				return null;
			}
		}

		public static JsonConverter<JsonElement> JsonElementConverter
		{
			get
			{
				return null;
			}
		}

		[Nullable(new byte[] { 1, 2 })]
		public static JsonConverter<JsonNode> JsonNodeConverter
		{
			get
			{
				return null;
			}
		}

		[Nullable(new byte[] { 1, 2 })]
		public static JsonConverter<JsonObject> JsonObjectConverter
		{
			get
			{
				return null;
			}
		}

		[Nullable(new byte[] { 1, 2 })]
		public static JsonConverter<JsonValue> JsonValueConverter
		{
			get
			{
				return null;
			}
		}

		[Nullable(new byte[] { 1, 2 })]
		public static JsonConverter<JsonDocument> JsonDocumentConverter
		{
			get
			{
				return null;
			}
		}

		[Nullable(new byte[] { 1, 0 })]
		public static JsonConverter<Memory<byte>> MemoryByteConverter
		{
			get
			{
				return null;
			}
		}

		[Nullable(new byte[] { 1, 0 })]
		public static JsonConverter<ReadOnlyMemory<byte>> ReadOnlyMemoryByteConverter
		{
			get
			{
				return null;
			}
		}

		[Nullable(new byte[] { 1, 2 })]
		public static JsonConverter<object> ObjectConverter
		{
			get
			{
				return null;
			}
		}

		public static JsonConverter<float> SingleConverter
		{
			get
			{
				return null;
			}
		}

		[CLSCompliant(false)]
		public static JsonConverter<sbyte> SByteConverter
		{
			get
			{
				return null;
			}
		}

		[Nullable(new byte[] { 1, 2 })]
		public static JsonConverter<string> StringConverter
		{
			get
			{
				return null;
			}
		}

		public static JsonConverter<TimeSpan> TimeSpanConverter
		{
			get
			{
				return null;
			}
		}

		[CLSCompliant(false)]
		public static JsonConverter<ushort> UInt16Converter
		{
			get
			{
				return null;
			}
		}

		[CLSCompliant(false)]
		public static JsonConverter<uint> UInt32Converter
		{
			get
			{
				return null;
			}
		}

		[CLSCompliant(false)]
		public static JsonConverter<ulong> UInt64Converter
		{
			get
			{
				return null;
			}
		}

		[Nullable(new byte[] { 1, 2 })]
		public static JsonConverter<Uri> UriConverter
		{
			get
			{
				return null;
			}
		}

		[Nullable(new byte[] { 1, 2 })]
		public static JsonConverter<Version> VersionConverter
		{
			get
			{
				return null;
			}
		}

		public static JsonTypeInfo<TElement[]> CreateArrayInfo<TElement>(JsonSerializerOptions options, JsonCollectionInfoValues<TElement[]> collectionInfo)
		{
			return null;
		}

		public static JsonTypeInfo<TCollection> CreateListInfo<TCollection, TElement>(JsonSerializerOptions options, JsonCollectionInfoValues<TCollection> collectionInfo) where TCollection : List<TElement>
		{
			return null;
		}

		public static JsonTypeInfo<TCollection> CreateDictionaryInfo<TCollection, TKey, TValue>(JsonSerializerOptions options, JsonCollectionInfoValues<TCollection> collectionInfo) where TCollection : Dictionary<TKey, TValue>
		{
			return null;
		}

		public static JsonTypeInfo<TCollection> CreateImmutableDictionaryInfo<TCollection, TKey, TValue>(JsonSerializerOptions options, JsonCollectionInfoValues<TCollection> collectionInfo, [Nullable(new byte[] { 1, 1, 0, 1, 1, 1 })] Func<IEnumerable<KeyValuePair<TKey, TValue>>, TCollection> createRangeFunc) where TCollection : IReadOnlyDictionary<TKey, TValue>
		{
			return null;
		}

		public static JsonTypeInfo<TCollection> CreateIDictionaryInfo<TCollection, TKey, TValue>(JsonSerializerOptions options, JsonCollectionInfoValues<TCollection> collectionInfo) where TCollection : IDictionary<TKey, TValue>
		{
			return null;
		}

		public static JsonTypeInfo<TCollection> CreateIReadOnlyDictionaryInfo<TCollection, TKey, TValue>(JsonSerializerOptions options, JsonCollectionInfoValues<TCollection> collectionInfo) where TCollection : IReadOnlyDictionary<TKey, TValue>
		{
			return null;
		}

		public static JsonTypeInfo<TCollection> CreateImmutableEnumerableInfo<TCollection, TElement>(JsonSerializerOptions options, JsonCollectionInfoValues<TCollection> collectionInfo, Func<IEnumerable<TElement>, TCollection> createRangeFunc) where TCollection : IEnumerable<TElement>
		{
			return null;
		}

		public static JsonTypeInfo<TCollection> CreateIListInfo<TCollection>(JsonSerializerOptions options, JsonCollectionInfoValues<TCollection> collectionInfo) where TCollection : IList
		{
			return null;
		}

		public static JsonTypeInfo<TCollection> CreateIListInfo<TCollection, TElement>(JsonSerializerOptions options, JsonCollectionInfoValues<TCollection> collectionInfo) where TCollection : IList<TElement>
		{
			return null;
		}

		public static JsonTypeInfo<TCollection> CreateISetInfo<TCollection, TElement>(JsonSerializerOptions options, JsonCollectionInfoValues<TCollection> collectionInfo) where TCollection : ISet<TElement>
		{
			return null;
		}

		public static JsonTypeInfo<TCollection> CreateICollectionInfo<TCollection, TElement>(JsonSerializerOptions options, JsonCollectionInfoValues<TCollection> collectionInfo) where TCollection : ICollection<TElement>
		{
			return null;
		}

		public static JsonTypeInfo<TCollection> CreateStackInfo<TCollection, TElement>(JsonSerializerOptions options, JsonCollectionInfoValues<TCollection> collectionInfo) where TCollection : Stack<TElement>
		{
			return null;
		}

		public static JsonTypeInfo<TCollection> CreateQueueInfo<TCollection, TElement>(JsonSerializerOptions options, JsonCollectionInfoValues<TCollection> collectionInfo) where TCollection : Queue<TElement>
		{
			return null;
		}

		public static JsonTypeInfo<TCollection> CreateConcurrentStackInfo<TCollection, TElement>(JsonSerializerOptions options, JsonCollectionInfoValues<TCollection> collectionInfo) where TCollection : ConcurrentStack<TElement>
		{
			return null;
		}

		public static JsonTypeInfo<TCollection> CreateConcurrentQueueInfo<TCollection, TElement>(JsonSerializerOptions options, JsonCollectionInfoValues<TCollection> collectionInfo) where TCollection : ConcurrentQueue<TElement>
		{
			return null;
		}

		public static JsonTypeInfo<TCollection> CreateIEnumerableInfo<TCollection, TElement>(JsonSerializerOptions options, JsonCollectionInfoValues<TCollection> collectionInfo) where TCollection : IEnumerable<TElement>
		{
			return null;
		}

		public static JsonTypeInfo<TCollection> CreateIAsyncEnumerableInfo<TCollection, TElement>(JsonSerializerOptions options, JsonCollectionInfoValues<TCollection> collectionInfo) where TCollection : IAsyncEnumerable<TElement>
		{
			return null;
		}

		public static JsonTypeInfo<TCollection> CreateIDictionaryInfo<TCollection>(JsonSerializerOptions options, JsonCollectionInfoValues<TCollection> collectionInfo) where TCollection : IDictionary
		{
			return null;
		}

		public static JsonTypeInfo<TCollection> CreateStackInfo<TCollection>(JsonSerializerOptions options, JsonCollectionInfoValues<TCollection> collectionInfo, [Nullable(new byte[] { 1, 1, 2 })] Action<TCollection, object> addFunc) where TCollection : IEnumerable
		{
			return null;
		}

		public static JsonTypeInfo<TCollection> CreateQueueInfo<TCollection>(JsonSerializerOptions options, JsonCollectionInfoValues<TCollection> collectionInfo, [Nullable(new byte[] { 1, 1, 2 })] Action<TCollection, object> addFunc) where TCollection : IEnumerable
		{
			return null;
		}

		private static JsonTypeInfo<TCollection> CreateStackOrQueueInfo<TCollection>(JsonSerializerOptions options, JsonCollectionInfoValues<TCollection> collectionInfo, Action<TCollection, object> addFunc) where TCollection : IEnumerable
		{
			return null;
		}

		public static JsonTypeInfo<TCollection> CreateIEnumerableInfo<TCollection>(JsonSerializerOptions options, JsonCollectionInfoValues<TCollection> collectionInfo) where TCollection : IEnumerable
		{
			return null;
		}

		public static JsonTypeInfo<Memory<TElement>> CreateMemoryInfo<TElement>(JsonSerializerOptions options, [Nullable(new byte[] { 1, 0, 1 })] JsonCollectionInfoValues<Memory<TElement>> collectionInfo)
		{
			return null;
		}

		public static JsonTypeInfo<ReadOnlyMemory<TElement>> CreateReadOnlyMemoryInfo<TElement>(JsonSerializerOptions options, [Nullable(new byte[] { 1, 0, 1 })] JsonCollectionInfoValues<ReadOnlyMemory<TElement>> collectionInfo)
		{
			return null;
		}

		public static JsonConverter<T> GetUnsupportedTypeConverter<T>()
		{
			return null;
		}

		public static JsonConverter<T> GetEnumConverter<T>(JsonSerializerOptions options) where T : struct, Enum
		{
			return null;
		}

		[NullableContext(0)]
		public static JsonConverter<T?> GetNullableConverter<T>([Nullable(new byte[] { 1, 0 })] JsonTypeInfo<T> underlyingTypeInfo) where T : struct
		{
			return null;
		}

		[NullableContext(0)]
		public static JsonConverter<T?> GetNullableConverter<T>([Nullable(1)] JsonSerializerOptions options) where T : struct
		{
			return null;
		}

		internal static JsonConverter<T> GetTypedConverter<T>(JsonConverter converter)
		{
			return null;
		}

		private static JsonTypeInfo<T> CreateCore<T>(JsonConverter converter, JsonSerializerOptions options)
		{
			return null;
		}

		private static JsonTypeInfo<T> CreateCore<T>(JsonSerializerOptions options, JsonObjectInfoValues<T> objectInfo)
		{
			return null;
		}

		private static JsonTypeInfo<T> CreateCore<T>(JsonSerializerOptions options, JsonCollectionInfoValues<T> collectionInfo, JsonConverter<T> converter, object createObjectWithArgs = null, object addFunc = null)
		{
			return null;
		}

		private static JsonConverter<T> GetConverter<T>(JsonObjectInfoValues<T> objectInfo)
		{
			return null;
		}

		private static void PopulateParameterInfoValues(JsonTypeInfo typeInfo, Func<JsonParameterInfoValues[]> paramFactory)
		{
		}

		internal static void PopulateProperties(JsonTypeInfo typeInfo, JsonTypeInfo.JsonPropertyInfoList propertyList, Func<JsonSerializerContext, JsonPropertyInfo[]> propInitFunc)
		{
		}

		private static JsonPropertyInfo<T> CreatePropertyInfoCore<T>(JsonPropertyInfoValues<T> propertyInfoValues, JsonSerializerOptions options)
		{
			return null;
		}

		private static void DeterminePropertyName(JsonPropertyInfo propertyInfo, string declaredPropertyName, string declaredJsonPropertyName)
		{
		}

		public static JsonPropertyInfo CreatePropertyInfo<T>(JsonSerializerOptions options, JsonPropertyInfoValues<T> propertyInfo)
		{
			return null;
		}

		public static JsonTypeInfo<T> CreateObjectInfo<T>(JsonSerializerOptions options, JsonObjectInfoValues<T> objectInfo)
		{
			return null;
		}

		public static JsonTypeInfo<T> CreateValueInfo<T>(JsonSerializerOptions options, JsonConverter converter)
		{
			return null;
		}
	}
}
