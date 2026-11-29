using System;
using System.CodeDom.Compiler;
using System.Reflection;
using System.Text.Json;
using System.Text.Json.Serialization;
using System.Text.Json.Serialization.Metadata;
using Framework.Http.Dto.Error;
using Framework.Http.Dto.Request;
using Framework.Http.Dto.Response;

namespace Framework.Http.Context;

[JsonSourceGenerationOptions(AllowOutOfOrderMetadataProperties = true)]
[JsonSerializable(typeof(Credentials))]
[JsonSerializable(typeof(LoginResponse))]
[JsonSerializable(typeof(LoginError))]
[GeneratedCode("System.Text.Json.SourceGeneration", "10.0.14.27113")]
public class LoginContext : JsonSerializerContext, IJsonTypeInfoResolver
{
	private JsonTypeInfo<bool>? _Boolean;

	private JsonTypeInfo<LoginError>? _LoginError;

	private JsonTypeInfo<LoginError.Authorization>? _Authorization;

	private JsonTypeInfo<LoginError.AuthorizationMessage>? _AuthorizationMessage;

	private JsonTypeInfo<LoginError.Database>? _Database;

	private JsonTypeInfo<LoginError.DatabaseMessage>? _DatabaseMessage;

	private JsonTypeInfo<Credentials>? _Credentials;

	private JsonTypeInfo<LoginResponse>? _LoginResponse;

	private JsonTypeInfo<string>? _String;

	private static readonly JsonSerializerOptions s_defaultOptions;

	private const BindingFlags InstanceMemberBindingFlags = BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic;

	private static readonly JsonEncodedText PropName_message;

	private static readonly JsonEncodedText PropName_jwt;

	private static readonly JsonEncodedText PropName_auth_token;

	private static readonly JsonEncodedText PropName_new_user;

	public JsonTypeInfo<bool> Boolean => null;

	public JsonTypeInfo<LoginError> LoginError => null;

	public JsonTypeInfo<LoginError.Authorization> Authorization => null;

	public JsonTypeInfo<LoginError.AuthorizationMessage> AuthorizationMessage => null;

	public JsonTypeInfo<LoginError.Database> Database => null;

	public JsonTypeInfo<LoginError.DatabaseMessage> DatabaseMessage => null;

	public JsonTypeInfo<Credentials> Credentials => null;

	public JsonTypeInfo<LoginResponse> LoginResponse => null;

	public JsonTypeInfo<string> String => null;

	public static LoginContext Default { get; }

	protected override JsonSerializerOptions? GeneratedSerializerOptions { get; }

	private JsonTypeInfo<bool> Create_Boolean(JsonSerializerOptions options)
	{
		return null;
	}

	private JsonTypeInfo<LoginError> Create_LoginError(JsonSerializerOptions options)
	{
		return null;
	}

	private static JsonPropertyInfo[] LoginErrorPropInit(JsonSerializerOptions options)
	{
		return null;
	}

	private JsonTypeInfo<LoginError.Authorization> Create_Authorization(JsonSerializerOptions options)
	{
		return null;
	}

	private static JsonPropertyInfo[] AuthorizationPropInit(JsonSerializerOptions options)
	{
		return null;
	}

	private void AuthorizationSerializeHandler(Utf8JsonWriter writer, LoginError.Authorization? value)
	{
	}

	private static JsonParameterInfoValues[] AuthorizationCtorParamInit()
	{
		return null;
	}

	private JsonTypeInfo<LoginError.AuthorizationMessage> Create_AuthorizationMessage(JsonSerializerOptions options)
	{
		return null;
	}

	private JsonTypeInfo<LoginError.Database> Create_Database(JsonSerializerOptions options)
	{
		return null;
	}

	private static JsonPropertyInfo[] DatabasePropInit(JsonSerializerOptions options)
	{
		return null;
	}

	private void DatabaseSerializeHandler(Utf8JsonWriter writer, LoginError.Database? value)
	{
	}

	private static JsonParameterInfoValues[] DatabaseCtorParamInit()
	{
		return null;
	}

	private JsonTypeInfo<LoginError.DatabaseMessage> Create_DatabaseMessage(JsonSerializerOptions options)
	{
		return null;
	}

	private JsonTypeInfo<Credentials> Create_Credentials(JsonSerializerOptions options)
	{
		return null;
	}

	private static JsonPropertyInfo[] CredentialsPropInit(JsonSerializerOptions options)
	{
		return null;
	}

	private void CredentialsSerializeHandler(Utf8JsonWriter writer, Credentials? value)
	{
	}

	private static JsonParameterInfoValues[] CredentialsCtorParamInit()
	{
		return null;
	}

	private JsonTypeInfo<LoginResponse> Create_LoginResponse(JsonSerializerOptions options)
	{
		return null;
	}

	private static JsonPropertyInfo[] LoginResponsePropInit(JsonSerializerOptions options)
	{
		return null;
	}

	private void LoginResponseSerializeHandler(Utf8JsonWriter writer, LoginResponse? value)
	{
	}

	private static JsonParameterInfoValues[] LoginResponseCtorParamInit()
	{
		return null;
	}

	private JsonTypeInfo<string> Create_String(JsonSerializerOptions options)
	{
		return null;
	}

	public LoginContext()
		: base(null)
	{
	}

	public LoginContext(JsonSerializerOptions options)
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
