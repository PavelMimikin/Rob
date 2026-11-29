using System;
using System.CodeDom.Compiler;
using System.Reflection;
using System.Text.Json;
using System.Text.Json.Serialization;
using System.Text.Json.Serialization.Metadata;
using Framework.Http.Dto.Error;
using Framework.Http.Dto.Request;

namespace Framework.Http.Context;

[JsonSourceGenerationOptions(AllowOutOfOrderMetadataProperties = true)]
[JsonSerializable(typeof(Credentials))]
[JsonSerializable(typeof(LinkError))]
[GeneratedCode("System.Text.Json.SourceGeneration", "10.0.14.27113")]
public class LinkContext : JsonSerializerContext, IJsonTypeInfoResolver
{
	private JsonTypeInfo<LinkError>? _LinkError;

	private JsonTypeInfo<LinkError.Authorization>? _Authorization;

	private JsonTypeInfo<LinkError.AuthorizationMessage>? _AuthorizationMessage;

	private JsonTypeInfo<LinkError.Database>? _Database;

	private JsonTypeInfo<LinkError.DatabaseMessage>? _DatabaseMessage;

	private JsonTypeInfo<Credentials>? _Credentials;

	private JsonTypeInfo<string>? _String;

	private static readonly JsonSerializerOptions s_defaultOptions;

	private const BindingFlags InstanceMemberBindingFlags = BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic;

	private static readonly JsonEncodedText PropName_message;

	private static readonly JsonEncodedText PropName_jwt;

	public JsonTypeInfo<LinkError> LinkError => null;

	public JsonTypeInfo<LinkError.Authorization> Authorization => null;

	public JsonTypeInfo<LinkError.AuthorizationMessage> AuthorizationMessage => null;

	public JsonTypeInfo<LinkError.Database> Database => null;

	public JsonTypeInfo<LinkError.DatabaseMessage> DatabaseMessage => null;

	public JsonTypeInfo<Credentials> Credentials => null;

	public JsonTypeInfo<string> String => null;

	public static LinkContext Default { get; }

	protected override JsonSerializerOptions? GeneratedSerializerOptions { get; }

	private JsonTypeInfo<LinkError> Create_LinkError(JsonSerializerOptions options)
	{
		return null;
	}

	private static JsonPropertyInfo[] LinkErrorPropInit(JsonSerializerOptions options)
	{
		return null;
	}

	private JsonTypeInfo<LinkError.Authorization> Create_Authorization(JsonSerializerOptions options)
	{
		return null;
	}

	private static JsonPropertyInfo[] AuthorizationPropInit(JsonSerializerOptions options)
	{
		return null;
	}

	private void AuthorizationSerializeHandler(Utf8JsonWriter writer, LinkError.Authorization? value)
	{
	}

	private static JsonParameterInfoValues[] AuthorizationCtorParamInit()
	{
		return null;
	}

	private JsonTypeInfo<LinkError.AuthorizationMessage> Create_AuthorizationMessage(JsonSerializerOptions options)
	{
		return null;
	}

	private JsonTypeInfo<LinkError.Database> Create_Database(JsonSerializerOptions options)
	{
		return null;
	}

	private static JsonPropertyInfo[] DatabasePropInit(JsonSerializerOptions options)
	{
		return null;
	}

	private void DatabaseSerializeHandler(Utf8JsonWriter writer, LinkError.Database? value)
	{
	}

	private static JsonParameterInfoValues[] DatabaseCtorParamInit()
	{
		return null;
	}

	private JsonTypeInfo<LinkError.DatabaseMessage> Create_DatabaseMessage(JsonSerializerOptions options)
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

	private JsonTypeInfo<string> Create_String(JsonSerializerOptions options)
	{
		return null;
	}

	public LinkContext()
		: base(null)
	{
	}

	public LinkContext(JsonSerializerOptions options)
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
