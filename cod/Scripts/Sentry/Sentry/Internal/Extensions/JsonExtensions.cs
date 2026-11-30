using System;
using System.Collections.Concurrent;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using System.Text.Json;
using System.Text.Json.Serialization;
using Sentry.Extensibility;

namespace Sentry.Internal.Extensions
{
	[NullableContext(1)]
	[Nullable(0)]
	internal static class JsonExtensions
	{
		private static readonly JsonConverter[] DefaultConverters;

		private static List<JsonConverter> CustomConverters;

		private static JsonSerializerOptions SerializerOptions;

		private static JsonSerializerOptions AltSerializerOptions;

		private static List<JsonSerializerContext> DefaultSerializerContexts;

		private static List<JsonSerializerContext> ReferencePreservingSerializerContexts;

		private static List<Func<JsonSerializerOptions, JsonSerializerContext>> JsonSerializerContextBuilders;

		internal static bool JsonPreserveReferences { get; set; }

		static JsonExtensions()
		{
		}

		private static JsonSerializerOptions BuildOptions(bool preserveReferences)
		{
			return null;
		}

		internal static void AddJsonSerializerContext<T>(Func<JsonSerializerOptions, T> jsonSerializerContextBuilder) where T : JsonSerializerContext
		{
		}

		internal static void ResetSerializerOptions()
		{
		}

		internal static void AddJsonConverter(JsonConverter converter)
		{
		}

		public static void Deconstruct(this JsonProperty jsonProperty, out string name, out JsonElement value)
		{
			name = null;
			value = default(JsonElement);
		}

		public static Dictionary<string, object> GetDictionaryOrNull(this JsonElement json)
		{
			return null;
		}

		[NullableContext(0)]
		public static Dictionary<string, TValue> GetDictionaryOrNull<TValue>(this JsonElement json, [Nullable(1)] Func<JsonElement, TValue> factory) where TValue : ISentryJsonSerializable
		{
			return null;
		}

		public static ConcurrentDictionary<string, object> GetConcurrentDictionaryOrNull(this JsonElement json)
		{
			return null;
		}

		public static Dictionary<string, string> GetStringDictionaryOrNull(this JsonElement json)
		{
			return null;
		}

		public static JsonElement? GetPropertyOrNull(this JsonElement json, string name)
		{
			return null;
		}

		[NullableContext(2)]
		public static object GetDynamicOrNull(this JsonElement json)
		{
			return null;
		}

		[NullableContext(2)]
		private static object GetNumber(this JsonElement json)
		{
			return null;
		}

		public static DateTimeOffset? GetSafeDateTimeOffset(this JsonElement json, string propertyName)
		{
			return null;
		}

		public static long? GetHexAsLong(this JsonElement json)
		{
			return null;
		}

		public static string GetStringOrThrow(this JsonElement json)
		{
			return null;
		}

		public static void WriteDictionaryValue(this Utf8JsonWriter writer, [Nullable(new byte[] { 2, 0, 1, 2 })] IEnumerable<KeyValuePair<string, object>> dic, [Nullable(2)] IDiagnosticLogger logger, bool includeNullValues = true)
		{
		}

		[NullableContext(2)]
		public static void WriteDictionaryValue<TValue>([Nullable(1)] this Utf8JsonWriter writer, [Nullable(new byte[] { 2, 0, 1, 1 })] IEnumerable<KeyValuePair<string, TValue>> dic, IDiagnosticLogger logger, bool includeNullValues = true) where TValue : ISentryJsonSerializable
		{
		}

		public static void WriteStringDictionaryValue(this Utf8JsonWriter writer, [Nullable(new byte[] { 2, 0, 1, 2 })] IEnumerable<KeyValuePair<string, string>> dic)
		{
		}

		public static void WriteDictionary(this Utf8JsonWriter writer, string propertyName, [Nullable(new byte[] { 2, 0, 1, 2 })] IEnumerable<KeyValuePair<string, object>> dic, [Nullable(2)] IDiagnosticLogger logger)
		{
		}

		public static void WriteDictionary<TValue>(this Utf8JsonWriter writer, string propertyName, [Nullable(new byte[] { 2, 0, 1, 1 })] IEnumerable<KeyValuePair<string, TValue>> dic, [Nullable(2)] IDiagnosticLogger logger) where TValue : ISentryJsonSerializable
		{
		}

		public static void WriteStringDictionary(this Utf8JsonWriter writer, string propertyName, [Nullable(new byte[] { 2, 0, 1, 2 })] IEnumerable<KeyValuePair<string, string>> dic)
		{
		}

		[NullableContext(2)]
		public static void WriteArrayValue<T>([Nullable(1)] this Utf8JsonWriter writer, [Nullable(new byte[] { 2, 1 })] IEnumerable<T> arr, IDiagnosticLogger logger)
		{
		}

		public static void WriteArray<T>(this Utf8JsonWriter writer, string propertyName, [Nullable(new byte[] { 2, 1 })] IEnumerable<T> arr, [Nullable(2)] IDiagnosticLogger logger)
		{
		}

		public static void WriteStringArrayValue(this Utf8JsonWriter writer, [Nullable(2)] IEnumerable<string> arr)
		{
		}

		public static void WriteStringArray(this Utf8JsonWriter writer, string propertyName, [Nullable(2)] IEnumerable<string> arr)
		{
		}

		public static void WriteSerializableValue(this Utf8JsonWriter writer, ISentryJsonSerializable value, [Nullable(2)] IDiagnosticLogger logger)
		{
		}

		public static void WriteSerializable(this Utf8JsonWriter writer, string propertyName, ISentryJsonSerializable value, [Nullable(2)] IDiagnosticLogger logger)
		{
		}

		[NullableContext(2)]
		public static void WriteDynamicValue([Nullable(1)] this Utf8JsonWriter writer, object value, IDiagnosticLogger logger)
		{
		}

		internal static string ToUtf8Json(this object value, bool preserveReferences = false)
		{
			return null;
		}

		private static JsonSerializerContext GetSerializerContext(Type type, bool preserveReferences = false)
		{
			return null;
		}

		private static byte[] InternalSerializeToUtf8Bytes(object value)
		{
			return null;
		}

		private static void InternalSerialize(Utf8JsonWriter writer, object value, bool preserveReferences = false)
		{
		}

		public static void WriteDynamic(this Utf8JsonWriter writer, string propertyName, [Nullable(2)] object value, [Nullable(2)] IDiagnosticLogger logger)
		{
		}

		public static void WriteBooleanIfNotNull(this Utf8JsonWriter writer, string propertyName, bool? value)
		{
		}

		public static void WriteBooleanIfTrue(this Utf8JsonWriter writer, string propertyName, bool? value)
		{
		}

		public static void WriteNumberIfNotNull(this Utf8JsonWriter writer, string propertyName, short? value)
		{
		}

		public static void WriteNumberIfNotNull(this Utf8JsonWriter writer, string propertyName, int? value)
		{
		}

		public static void WriteNumberIfNotNull(this Utf8JsonWriter writer, string propertyName, long? value)
		{
		}

		public static void WriteNumberIfNotNull(this Utf8JsonWriter writer, string propertyName, float? value)
		{
		}

		public static void WriteNumberIfNotNull(this Utf8JsonWriter writer, string propertyName, double? value)
		{
		}

		public static void WriteNumberIfNotZero(this Utf8JsonWriter writer, string propertyName, short value)
		{
		}

		public static void WriteNumberIfNotZero(this Utf8JsonWriter writer, string propertyName, int value)
		{
		}

		public static void WriteNumberIfNotZero(this Utf8JsonWriter writer, string propertyName, long value)
		{
		}

		public static void WriteNumberIfNotZero(this Utf8JsonWriter writer, string propertyName, float value)
		{
		}

		public static void WriteNumberIfNotZero(this Utf8JsonWriter writer, string propertyName, double value)
		{
		}

		public static void WriteStringIfNotWhiteSpace(this Utf8JsonWriter writer, string propertyName, [Nullable(2)] string value)
		{
		}

		public static void WriteStringIfNotNull(this Utf8JsonWriter writer, string propertyName, DateTimeOffset? value)
		{
		}

		public static void WriteSerializableIfNotNull(this Utf8JsonWriter writer, string propertyName, [Nullable(2)] ISentryJsonSerializable value, [Nullable(2)] IDiagnosticLogger logger)
		{
		}

		public static void WriteDictionaryIfNotEmpty(this Utf8JsonWriter writer, string propertyName, [Nullable(new byte[] { 2, 0, 1, 2 })] IEnumerable<KeyValuePair<string, object>> dic, [Nullable(2)] IDiagnosticLogger logger)
		{
		}

		public static void WriteDictionaryIfNotEmpty<TValue>(this Utf8JsonWriter writer, string propertyName, [Nullable(new byte[] { 2, 0, 1, 1 })] IEnumerable<KeyValuePair<string, TValue>> dic, [Nullable(2)] IDiagnosticLogger logger) where TValue : ISentryJsonSerializable
		{
		}

		public static void WriteStringDictionaryIfNotEmpty(this Utf8JsonWriter writer, string propertyName, [Nullable(new byte[] { 2, 0, 1, 2 })] IEnumerable<KeyValuePair<string, string>> dic)
		{
		}

		public static void WriteArrayIfNotEmpty<T>(this Utf8JsonWriter writer, string propertyName, [Nullable(new byte[] { 2, 1 })] IEnumerable<T> arr, [Nullable(2)] IDiagnosticLogger logger)
		{
		}

		public static void WriteStringArrayIfNotEmpty(this Utf8JsonWriter writer, string propertyName, [Nullable(2)] IEnumerable<string> arr)
		{
		}

		public static void WriteDynamicIfNotNull(this Utf8JsonWriter writer, string propertyName, [Nullable(2)] object value, [Nullable(2)] IDiagnosticLogger logger)
		{
		}

		public static void WriteString(this Utf8JsonWriter writer, string propertyName, [Nullable(2)] IEnumeration value)
		{
		}
	}
}
