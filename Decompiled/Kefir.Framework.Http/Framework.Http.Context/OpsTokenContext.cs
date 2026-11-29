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
[JsonSerializable(typeof(OpsTokenResponse))]
[JsonSerializable(typeof(OpsTokenError))]
[GeneratedCode("System.Text.Json.SourceGeneration", "10.0.14.27113")]
public class OpsTokenContext : JsonSerializerContext, IJsonTypeInfoResolver
{
	private JsonTypeInfo<OpsTokenError>? _OpsTokenError;

	private JsonTypeInfo<OpsTokenError.Database>? _Database;

	private JsonTypeInfo<OpsTokenError.DatabaseMessage>? _DatabaseMessage;

	private JsonTypeInfo<OpsTokenError.Token>? _Token;

	private JsonTypeInfo<OpsTokenError.TokenMessage>? _TokenMessage;

	private JsonTypeInfo<OpsTokenResponse>? _OpsTokenResponse;

	private JsonTypeInfo<string>? _String;

	private static readonly JsonSerializerOptions s_defaultOptions;

	private const BindingFlags InstanceMemberBindingFlags = BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic;

	private static readonly JsonEncodedText PropName_message;

	private static readonly JsonEncodedText PropName_token;

	public JsonTypeInfo<OpsTokenError> OpsTokenError => null;

	public JsonTypeInfo<OpsTokenError.Database> Database => null;

	public JsonTypeInfo<OpsTokenError.DatabaseMessage> DatabaseMessage => null;

	public JsonTypeInfo<OpsTokenError.Token> Token => null;

	public JsonTypeInfo<OpsTokenError.TokenMessage> TokenMessage => null;

	public JsonTypeInfo<OpsTokenResponse> OpsTokenResponse => null;

	public JsonTypeInfo<string> String => null;

	public static OpsTokenContext Default { get; }

	protected override JsonSerializerOptions? GeneratedSerializerOptions { get; }

	private JsonTypeInfo<OpsTokenError> Create_OpsTokenError(JsonSerializerOptions options)
	{
		return null;
	}

	private static JsonPropertyInfo[] OpsTokenErrorPropInit(JsonSerializerOptions options)
	{
		return null;
	}

	private JsonTypeInfo<OpsTokenError.Database> Create_Database(JsonSerializerOptions options)
	{
		return null;
	}

	private static JsonPropertyInfo[] DatabasePropInit(JsonSerializerOptions options)
	{
		return null;
	}

	private void DatabaseSerializeHandler(Utf8JsonWriter writer, OpsTokenError.Database? value)
	{
	}

	private static JsonParameterInfoValues[] DatabaseCtorParamInit()
	{
		return null;
	}

	private JsonTypeInfo<OpsTokenError.DatabaseMessage> Create_DatabaseMessage(JsonSerializerOptions options)
	{
		return null;
	}

	private JsonTypeInfo<OpsTokenError.Token> Create_Token(JsonSerializerOptions options)
	{
		return null;
	}

	private static JsonPropertyInfo[] TokenPropInit(JsonSerializerOptions options)
	{
		return null;
	}

	private void TokenSerializeHandler(Utf8JsonWriter writer, OpsTokenError.Token? value)
	{
	}

	private static JsonParameterInfoValues[] TokenCtorParamInit()
	{
		return null;
	}

	private JsonTypeInfo<OpsTokenError.TokenMessage> Create_TokenMessage(JsonSerializerOptions options)
	{
		return null;
	}

	private JsonTypeInfo<OpsTokenResponse> Create_OpsTokenResponse(JsonSerializerOptions options)
	{
		return null;
	}

	private static JsonPropertyInfo[] OpsTokenResponsePropInit(JsonSerializerOptions options)
	{
		return null;
	}

	private void OpsTokenResponseSerializeHandler(Utf8JsonWriter writer, OpsTokenResponse? value)
	{
	}

	private static JsonParameterInfoValues[] OpsTokenResponseCtorParamInit()
	{
		return null;
	}

	private JsonTypeInfo<string> Create_String(JsonSerializerOptions options)
	{
		return null;
	}

	public OpsTokenContext()
		: base(null)
	{
	}

	public OpsTokenContext(JsonSerializerOptions options)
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
