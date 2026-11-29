using System;
using System.Collections.Concurrent;
using System.Collections.Generic;
using System.Text.Json;
using System.Text.Json.Serialization;
using Sentry.Extensibility;

namespace Sentry.Internal.Extensions;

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

	internal static void AddJsonSerializerContext<T>(Func<JsonSerializerOptions, T> jsonSerializerContextBuilder) where T : notnull, JsonSerializerContext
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
		value = default;
	}

	public static Dictionary<string, object> GetDictionaryOrNull(this JsonElement json)
	{
		return null;
	}

	public static Dictionary<string, TValue> GetDictionaryOrNull<TValue>(this JsonElement json, Func<JsonElement, TValue> factory) where TValue : ISentryJsonSerializable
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

	public static object? GetDynamicOrNull(this JsonElement json)
	{
		return null;
	}

	private static object? GetNumber(this JsonElement json)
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

	public static void WriteDictionaryValue(this Utf8JsonWriter writer, IEnumerable<KeyValuePair<string, object?>>? dic, IDiagnosticLogger? logger, bool includeNullValues = true)
	{
	}

	public static void WriteDictionaryValue<TValue>(this Utf8JsonWriter writer, IEnumerable<KeyValuePair<string, TValue>>? dic, IDiagnosticLogger? logger, bool includeNullValues = true) where TValue : ISentryJsonSerializable?
	{
	}

	public static void WriteStringDictionaryValue(this Utf8JsonWriter writer, IEnumerable<KeyValuePair<string, string?>>? dic)
	{
	}

	public static void WriteDictionary(this Utf8JsonWriter writer, string propertyName, IEnumerable<KeyValuePair<string, object?>>? dic, IDiagnosticLogger? logger)
	{
	}

	public static void WriteDictionary<TValue>(this Utf8JsonWriter writer, string propertyName, IEnumerable<KeyValuePair<string, TValue>>? dic, IDiagnosticLogger? logger) where TValue : notnull, ISentryJsonSerializable
	{
	}

	public static void WriteStringDictionary(this Utf8JsonWriter writer, string propertyName, IEnumerable<KeyValuePair<string, string?>>? dic)
	{
	}

	public static void WriteArrayValue<T>(this Utf8JsonWriter writer, IEnumerable<T>? arr, IDiagnosticLogger? logger)
	{
	}

	public static void WriteArray<T>(this Utf8JsonWriter writer, string propertyName, IEnumerable<T>? arr, IDiagnosticLogger? logger) where T : notnull
	{
	}

	public static void WriteStringArrayValue(this Utf8JsonWriter writer, IEnumerable<string?>? arr)
	{
	}

	public static void WriteStringArray(this Utf8JsonWriter writer, string propertyName, IEnumerable<string?>? arr)
	{
	}

	public static void WriteSerializableValue(this Utf8JsonWriter writer, ISentryJsonSerializable value, IDiagnosticLogger? logger)
	{
	}

	public static void WriteSerializable(this Utf8JsonWriter writer, string propertyName, ISentryJsonSerializable value, IDiagnosticLogger? logger)
	{
	}

	public static void WriteDynamicValue(this Utf8JsonWriter writer, object? value, IDiagnosticLogger? logger)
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

	public static void WriteDynamic(this Utf8JsonWriter writer, string propertyName, object? value, IDiagnosticLogger? logger)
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

	public static void WriteStringIfNotWhiteSpace(this Utf8JsonWriter writer, string propertyName, string? value)
	{
	}

	public static void WriteStringIfNotNull(this Utf8JsonWriter writer, string propertyName, DateTimeOffset? value)
	{
	}

	public static void WriteSerializableIfNotNull(this Utf8JsonWriter writer, string propertyName, ISentryJsonSerializable? value, IDiagnosticLogger? logger)
	{
	}

	public static void WriteDictionaryIfNotEmpty(this Utf8JsonWriter writer, string propertyName, IEnumerable<KeyValuePair<string, object?>>? dic, IDiagnosticLogger? logger)
	{
	}

	public static void WriteDictionaryIfNotEmpty<TValue>(this Utf8JsonWriter writer, string propertyName, IEnumerable<KeyValuePair<string, TValue>>? dic, IDiagnosticLogger? logger) where TValue : notnull, ISentryJsonSerializable
	{
	}

	public static void WriteStringDictionaryIfNotEmpty(this Utf8JsonWriter writer, string propertyName, IEnumerable<KeyValuePair<string, string?>>? dic)
	{
	}

	public static void WriteArrayIfNotEmpty<T>(this Utf8JsonWriter writer, string propertyName, IEnumerable<T>? arr, IDiagnosticLogger? logger) where T : notnull
	{
	}

	public static void WriteStringArrayIfNotEmpty(this Utf8JsonWriter writer, string propertyName, IEnumerable<string?>? arr)
	{
	}

	public static void WriteDynamicIfNotNull(this Utf8JsonWriter writer, string propertyName, object? value, IDiagnosticLogger? logger)
	{
	}

	public static void WriteString(this Utf8JsonWriter writer, string propertyName, IEnumeration? value)
	{
	}
}
