using System.Diagnostics.CodeAnalysis;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using System.Text.Json.Nodes;
using System.Text.Json.Serialization;
using System.Text.Json.Serialization.Metadata;

namespace System.Text.Json
{
	[System.Runtime.CompilerServices.NullableContext(1)]
	[System.Runtime.CompilerServices.Nullable(0)]
	public static class JsonSerializer
	{
		[CompilerGenerated]
		private static readonly bool _003CIsReflectionEnabledByDefault_003Ek__BackingField;

		private static readonly byte[] s_idPropertyName;

		private static readonly byte[] s_refPropertyName;

		private static readonly byte[] s_typePropertyName;

		private static readonly byte[] s_valuesPropertyName;

		internal static readonly JsonEncodedText s_metadataId;

		internal static readonly JsonEncodedText s_metadataRef;

		internal static readonly JsonEncodedText s_metadataType;

		internal static readonly JsonEncodedText s_metadataValues;

		[FeatureSwitchDefinition("System.Text.Json.JsonSerializer.IsReflectionEnabledByDefault")]
		public static bool IsReflectionEnabledByDefault
		{
			[CompilerGenerated]
			get
			{
				return _003CIsReflectionEnabledByDefault_003Ek__BackingField;
			}
		}

		[System.Runtime.CompilerServices.NullableContext(2)]
		public static TValue Deserialize<TValue>(this JsonElement element, [System.Runtime.CompilerServices.Nullable(1)] JsonTypeInfo<TValue> jsonTypeInfo)
		{
			return default(TValue);
		}

		[RequiresUnreferencedCode("JSON serialization and deserialization might require types that cannot be statically analyzed. Use the overload that takes a JsonTypeInfo or JsonSerializerContext, or make sure all of the required types are preserved.")]
		[RequiresDynamicCode("JSON serialization and deserialization might require types that cannot be statically analyzed and might need runtime code generation. Use System.Text.Json source generation for native AOT applications.")]
		private static JsonTypeInfo GetTypeInfo(JsonSerializerOptions options, Type inputType)
		{
			return null;
		}

		[RequiresUnreferencedCode("JSON serialization and deserialization might require types that cannot be statically analyzed. Use the overload that takes a JsonTypeInfo or JsonSerializerContext, or make sure all of the required types are preserved.")]
		[RequiresDynamicCode("JSON serialization and deserialization might require types that cannot be statically analyzed and might need runtime code generation. Use System.Text.Json source generation for native AOT applications.")]
		private static JsonTypeInfo<T> GetTypeInfo<T>(JsonSerializerOptions options)
		{
			return null;
		}

		internal static bool IsValidNumberHandlingValue(JsonNumberHandling handling)
		{
			return false;
		}

		internal static bool IsValidCreationHandlingValue(JsonObjectCreationHandling handling)
		{
			return false;
		}

		internal static bool IsValidUnmappedMemberHandlingValue(JsonUnmappedMemberHandling handling)
		{
			return false;
		}

		internal static T UnboxOnRead<T>(object value)
		{
			return default(T);
		}

		internal static T UnboxOnWrite<T>(object value)
		{
			return default(T);
		}

		internal static bool TryReadMetadata(JsonConverter converter, JsonTypeInfo jsonTypeInfo, ref Utf8JsonReader reader, [ScopedRef] ref ReadStack state)
		{
			return false;
		}

		internal static bool IsMetadataPropertyName(ReadOnlySpan<byte> propertyName, PolymorphicTypeResolver resolver)
		{
			return false;
		}

		internal static MetadataPropertyName GetMetadataPropertyName(ReadOnlySpan<byte> propertyName, PolymorphicTypeResolver resolver)
		{
			return MetadataPropertyName.None;
		}

		internal static bool TryHandleReferenceFromJsonElement(ref Utf8JsonReader reader, [ScopedRef] ref ReadStack state, JsonElement element, [System.Diagnostics.CodeAnalysis.NotNullWhen(true)] out object referenceValue)
		{
			referenceValue = null;
			return false;
		}

		internal static bool TryHandleReferenceFromJsonNode(ref Utf8JsonReader reader, [ScopedRef] ref ReadStack state, JsonNode jsonNode, [System.Diagnostics.CodeAnalysis.NotNullWhen(true)] out object referenceValue)
		{
			referenceValue = null;
			return false;
		}

		internal static void ValidateMetadataForObjectConverter(ref ReadStack state)
		{
		}

		internal static void ValidateMetadataForArrayConverter(JsonConverter converter, ref Utf8JsonReader reader, [ScopedRef] ref ReadStack state)
		{
		}

		internal static T ResolveReferenceId<T>(ref ReadStack state)
		{
			return default(T);
		}

		internal static JsonPropertyInfo LookupProperty(object obj, ReadOnlySpan<byte> unescapedPropertyName, ref ReadStack state, JsonSerializerOptions options, out bool useExtensionProperty, bool createExtensionProperty = true)
		{
			useExtensionProperty = default(bool);
			return null;
		}

		[MethodImpl(MethodImplOptions.AggressiveInlining)]
		internal static ReadOnlySpan<byte> GetPropertyName([ScopedRef] ref ReadStack state, ref Utf8JsonReader reader, JsonSerializerOptions options, out bool isAlreadyReadMetadataProperty)
		{
			//IL_0009: Unknown result type (might be due to invalid IL or missing references)
			//IL_000f: Unknown result type (might be due to invalid IL or missing references)
			isAlreadyReadMetadataProperty = default(bool);
			return default(ReadOnlySpan<byte>);
		}

		internal static void CreateExtensionDataProperty(object obj, JsonPropertyInfo jsonPropertyInfo, JsonSerializerOptions options)
		{
		}

		[System.Runtime.CompilerServices.NullableContext(2)]
		[RequiresUnreferencedCode("JSON serialization and deserialization might require types that cannot be statically analyzed. Use the overload that takes a JsonTypeInfo or JsonSerializerContext, or make sure all of the required types are preserved.")]
		[RequiresDynamicCode("JSON serialization and deserialization might require types that cannot be statically analyzed and might need runtime code generation. Use System.Text.Json source generation for native AOT applications.")]
		public static TValue Deserialize<TValue>([System.Runtime.CompilerServices.Nullable(0)] ReadOnlySpan<byte> utf8Json, JsonSerializerOptions options = null)
		{
			return default(TValue);
		}

		[System.Runtime.CompilerServices.NullableContext(2)]
		public static TValue Deserialize<TValue>([System.Runtime.CompilerServices.Nullable(0)] ReadOnlySpan<byte> utf8Json, [System.Runtime.CompilerServices.Nullable(1)] JsonTypeInfo<TValue> jsonTypeInfo)
		{
			return default(TValue);
		}

		private static TValue ReadFromSpan<TValue>(ReadOnlySpan<byte> utf8Json, JsonTypeInfo<TValue> jsonTypeInfo, int? actualByteCount = null)
		{
			return default(TValue);
		}

		[RequiresUnreferencedCode("JSON serialization and deserialization might require types that cannot be statically analyzed. Use the overload that takes a JsonTypeInfo or JsonSerializerContext, or make sure all of the required types are preserved.")]
		[RequiresDynamicCode("JSON serialization and deserialization might require types that cannot be statically analyzed and might need runtime code generation. Use System.Text.Json source generation for native AOT applications.")]
		public static byte[] SerializeToUtf8Bytes<TValue>(TValue value, [System.Runtime.CompilerServices.Nullable(2)] JsonSerializerOptions options = null)
		{
			return null;
		}

		public static byte[] SerializeToUtf8Bytes<TValue>(TValue value, JsonTypeInfo<TValue> jsonTypeInfo)
		{
			return null;
		}

		public static byte[] SerializeToUtf8Bytes([System.Runtime.CompilerServices.Nullable(2)] object value, JsonTypeInfo jsonTypeInfo)
		{
			return null;
		}

		private static byte[] WriteBytes<TValue>([In][IsReadOnly] ref TValue value, JsonTypeInfo<TValue> jsonTypeInfo)
		{
			return null;
		}

		private static byte[] WriteBytesAsObject(object value, JsonTypeInfo jsonTypeInfo)
		{
			return null;
		}

		internal static MetadataPropertyName WriteMetadataForObject(JsonConverter jsonConverter, ref WriteStack state, Utf8JsonWriter writer)
		{
			return MetadataPropertyName.None;
		}

		internal static MetadataPropertyName WriteMetadataForCollection(JsonConverter jsonConverter, ref WriteStack state, Utf8JsonWriter writer)
		{
			return MetadataPropertyName.None;
		}

		internal static bool TryGetReferenceForValue(object currentValue, ref WriteStack state, Utf8JsonWriter writer)
		{
			return false;
		}

		public static void Serialize<TValue>(Utf8JsonWriter writer, TValue value, JsonTypeInfo<TValue> jsonTypeInfo)
		{
		}

		public static void Serialize(Utf8JsonWriter writer, [System.Runtime.CompilerServices.Nullable(2)] object value, JsonTypeInfo jsonTypeInfo)
		{
		}
	}
}
