using System;
using System.CodeDom.Compiler;
using System.Collections.Generic;
using System.Text.Json;
using System.Text.Json.Serialization;
using System.Text.Json.Serialization.Metadata;

namespace Sentry.Internal.Extensions;

[JsonSerializable(typeof(GrowableArray<int>))]
[JsonSerializable(typeof(Dictionary<string, bool>))]
[JsonSerializable(typeof(Dictionary<string, object>))]
[GeneratedCode("System.Text.Json.SourceGeneration", "8.0.10.46610")]
internal class SentryJsonContext : JsonSerializerContext, IJsonTypeInfoResolver
{
	private JsonTypeInfo<bool>? _Boolean;

	private JsonTypeInfo<GrowableArray<int>>? _GrowableArrayInt32;

	private JsonTypeInfo<Dictionary<string, bool>>? _DictionaryStringBoolean;

	private JsonTypeInfo<Dictionary<string, object>>? _DictionaryStringObject;

	private JsonTypeInfo<int>? _Int32;

	private JsonTypeInfo<object>? _Object;

	private JsonTypeInfo<string>? _String;

	private static readonly JsonSerializerOptions s_defaultOptions;

	public JsonTypeInfo<bool> Boolean => null;

	public JsonTypeInfo<GrowableArray<int>> GrowableArrayInt32 => null;

	public JsonTypeInfo<Dictionary<string, bool>> DictionaryStringBoolean => null;

	public JsonTypeInfo<Dictionary<string, object>> DictionaryStringObject => null;

	public JsonTypeInfo<int> Int32 => null;

	public JsonTypeInfo<object> Object => null;

	public JsonTypeInfo<string> String => null;

	public static SentryJsonContext Default { get; }

	protected override JsonSerializerOptions? GeneratedSerializerOptions { get; }

	private JsonTypeInfo<bool> Create_Boolean(JsonSerializerOptions options)
	{
		return null;
	}

	private JsonTypeInfo<GrowableArray<int>> Create_GrowableArrayInt32(JsonSerializerOptions options)
	{
		return null;
	}

	private void GrowableArrayInt32SerializeHandler(Utf8JsonWriter writer, GrowableArray<int> value)
	{
	}

	private JsonTypeInfo<Dictionary<string, bool>> Create_DictionaryStringBoolean(JsonSerializerOptions options)
	{
		return null;
	}

	private void DictionaryStringBooleanSerializeHandler(Utf8JsonWriter writer, Dictionary<string, bool>? value)
	{
	}

	private JsonTypeInfo<Dictionary<string, object>> Create_DictionaryStringObject(JsonSerializerOptions options)
	{
		return null;
	}

	private JsonTypeInfo<int> Create_Int32(JsonSerializerOptions options)
	{
		return null;
	}

	private JsonTypeInfo<object> Create_Object(JsonSerializerOptions options)
	{
		return null;
	}

	private JsonTypeInfo<string> Create_String(JsonSerializerOptions options)
	{
		return null;
	}

	public SentryJsonContext()
	{
	}

	public SentryJsonContext(JsonSerializerOptions options)
	{
	}

	private static bool TryGetTypeInfoForRuntimeCustomConverter<TJsonMetadataType>(JsonSerializerOptions options, out JsonTypeInfo<TJsonMetadataType> jsonTypeInfo) where TJsonMetadataType : notnull
	{
		jsonTypeInfo = null;
		return false;
	}

	private static JsonConverter GetRuntimeConverterForType(Type type, JsonSerializerOptions options)
	{
		return null;
	}

	private static JsonConverter ExpandConverter(Type type, JsonConverter converter, JsonSerializerOptions options, bool validateCanConvert = true)
	{
		return null;
	}

	public override JsonTypeInfo GetTypeInfo(Type type)
	{
		return null;
	}

	JsonTypeInfo IJsonTypeInfoResolver.GetTypeInfo(Type type, JsonSerializerOptions options)
	{
		return null;
	}
}
