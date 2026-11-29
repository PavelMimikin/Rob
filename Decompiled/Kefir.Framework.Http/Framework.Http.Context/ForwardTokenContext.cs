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
[JsonSerializable(typeof(ForwardTokenResponse))]
[JsonSerializable(typeof(ForwardTokenError))]
[GeneratedCode("System.Text.Json.SourceGeneration", "10.0.14.27113")]
public class ForwardTokenContext : JsonSerializerContext, IJsonTypeInfoResolver
{
	private JsonTypeInfo<ForwardTokenError>? _ForwardTokenError;

	private JsonTypeInfo<ForwardTokenError.Database>? _Database;

	private JsonTypeInfo<ForwardTokenError.DatabaseMessage>? _DatabaseMessage;

	private JsonTypeInfo<ForwardTokenError.Token>? _Token;

	private JsonTypeInfo<ForwardTokenError.TokenMessage>? _TokenMessage;

	private JsonTypeInfo<ForwardTokenResponse>? _ForwardTokenResponse;

	private JsonTypeInfo<string>? _String;

	private static readonly JsonSerializerOptions s_defaultOptions;

	private const BindingFlags InstanceMemberBindingFlags = BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic;

	private static readonly JsonEncodedText PropName_message;

	private static readonly JsonEncodedText PropName_token;

	public JsonTypeInfo<ForwardTokenError> ForwardTokenError => null;

	public JsonTypeInfo<ForwardTokenError.Database> Database => null;

	public JsonTypeInfo<ForwardTokenError.DatabaseMessage> DatabaseMessage => null;

	public JsonTypeInfo<ForwardTokenError.Token> Token => null;

	public JsonTypeInfo<ForwardTokenError.TokenMessage> TokenMessage => null;

	public JsonTypeInfo<ForwardTokenResponse> ForwardTokenResponse => null;

	public JsonTypeInfo<string> String => null;

	public static ForwardTokenContext Default { get; }

	protected override JsonSerializerOptions? GeneratedSerializerOptions { get; }

	private JsonTypeInfo<ForwardTokenError> Create_ForwardTokenError(JsonSerializerOptions options)
	{
		return null;
	}

	private static JsonPropertyInfo[] ForwardTokenErrorPropInit(JsonSerializerOptions options)
	{
		return null;
	}

	private JsonTypeInfo<ForwardTokenError.Database> Create_Database(JsonSerializerOptions options)
	{
		return null;
	}

	private static JsonPropertyInfo[] DatabasePropInit(JsonSerializerOptions options)
	{
		return null;
	}

	private void DatabaseSerializeHandler(Utf8JsonWriter writer, ForwardTokenError.Database? value)
	{
	}

	private static JsonParameterInfoValues[] DatabaseCtorParamInit()
	{
		return null;
	}

	private JsonTypeInfo<ForwardTokenError.DatabaseMessage> Create_DatabaseMessage(JsonSerializerOptions options)
	{
		return null;
	}

	private JsonTypeInfo<ForwardTokenError.Token> Create_Token(JsonSerializerOptions options)
	{
		return null;
	}

	private static JsonPropertyInfo[] TokenPropInit(JsonSerializerOptions options)
	{
		return null;
	}

	private void TokenSerializeHandler(Utf8JsonWriter writer, ForwardTokenError.Token? value)
	{
	}

	private static JsonParameterInfoValues[] TokenCtorParamInit()
	{
		return null;
	}

	private JsonTypeInfo<ForwardTokenError.TokenMessage> Create_TokenMessage(JsonSerializerOptions options)
	{
		return null;
	}

	private JsonTypeInfo<ForwardTokenResponse> Create_ForwardTokenResponse(JsonSerializerOptions options)
	{
		return null;
	}

	private static JsonPropertyInfo[] ForwardTokenResponsePropInit(JsonSerializerOptions options)
	{
		return null;
	}

	private void ForwardTokenResponseSerializeHandler(Utf8JsonWriter writer, ForwardTokenResponse? value)
	{
	}

	private static JsonParameterInfoValues[] ForwardTokenResponseCtorParamInit()
	{
		return null;
	}

	private JsonTypeInfo<string> Create_String(JsonSerializerOptions options)
	{
		return null;
	}

	public ForwardTokenContext()
		: base(null)
	{
	}

	public ForwardTokenContext(JsonSerializerOptions options)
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
