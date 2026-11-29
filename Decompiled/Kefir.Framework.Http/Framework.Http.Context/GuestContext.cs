using System;
using System.CodeDom.Compiler;
using System.Reflection;
using System.Text.Json;
using System.Text.Json.Serialization;
using System.Text.Json.Serialization.Metadata;
using Framework.Http.Dto.Error;
using Framework.Http.Dto.Response;

namespace Framework.Http.Context;

[JsonSourceGenerationOptions(AllowOutOfOrderMetadataProperties = true)]
[JsonSerializable(typeof(GuestResponse))]
[JsonSerializable(typeof(GuestError))]
[GeneratedCode("System.Text.Json.SourceGeneration", "10.0.14.27113")]
public class GuestContext : JsonSerializerContext, IJsonTypeInfoResolver
{
	private JsonTypeInfo<bool>? _Boolean;

	private JsonTypeInfo<GuestError>? _GuestError;

	private JsonTypeInfo<GuestError.Database>? _Database;

	private JsonTypeInfo<GuestError.DatabaseMessage>? _DatabaseMessage;

	private JsonTypeInfo<GuestResponse>? _GuestResponse;

	private JsonTypeInfo<string>? _String;

	private static readonly JsonSerializerOptions s_defaultOptions;

	private const BindingFlags InstanceMemberBindingFlags = BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic;

	private static readonly JsonEncodedText PropName_message;

	private static readonly JsonEncodedText PropName_auth_token;

	private static readonly JsonEncodedText PropName_new_user;

	public JsonTypeInfo<bool> Boolean => null;

	public JsonTypeInfo<GuestError> GuestError => null;

	public JsonTypeInfo<GuestError.Database> Database => null;

	public JsonTypeInfo<GuestError.DatabaseMessage> DatabaseMessage => null;

	public JsonTypeInfo<GuestResponse> GuestResponse => null;

	public JsonTypeInfo<string> String => null;

	public static GuestContext Default { get; }

	protected override JsonSerializerOptions? GeneratedSerializerOptions { get; }

	private JsonTypeInfo<bool> Create_Boolean(JsonSerializerOptions options)
	{
		return null;
	}

	private JsonTypeInfo<GuestError> Create_GuestError(JsonSerializerOptions options)
	{
		return null;
	}

	private static JsonPropertyInfo[] GuestErrorPropInit(JsonSerializerOptions options)
	{
		return null;
	}

	private JsonTypeInfo<GuestError.Database> Create_Database(JsonSerializerOptions options)
	{
		return null;
	}

	private static JsonPropertyInfo[] DatabasePropInit(JsonSerializerOptions options)
	{
		return null;
	}

	private void DatabaseSerializeHandler(Utf8JsonWriter writer, GuestError.Database? value)
	{
	}

	private static JsonParameterInfoValues[] DatabaseCtorParamInit()
	{
		return null;
	}

	private JsonTypeInfo<GuestError.DatabaseMessage> Create_DatabaseMessage(JsonSerializerOptions options)
	{
		return null;
	}

	private JsonTypeInfo<GuestResponse> Create_GuestResponse(JsonSerializerOptions options)
	{
		return null;
	}

	private static JsonPropertyInfo[] GuestResponsePropInit(JsonSerializerOptions options)
	{
		return null;
	}

	private void GuestResponseSerializeHandler(Utf8JsonWriter writer, GuestResponse? value)
	{
	}

	private static JsonParameterInfoValues[] GuestResponseCtorParamInit()
	{
		return null;
	}

	private JsonTypeInfo<string> Create_String(JsonSerializerOptions options)
	{
		return null;
	}

	public GuestContext()
		: base(null)
	{
	}

	public GuestContext(JsonSerializerOptions options)
		: base(null)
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
