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
[JsonSerializable(typeof(LinkResponse))]
[JsonSerializable(typeof(GetLinkError))]
[GeneratedCode("System.Text.Json.SourceGeneration", "10.0.14.27113")]
public class GetLinkContext : JsonSerializerContext, IJsonTypeInfoResolver
{
	private JsonTypeInfo<GetLinkError>? _GetLinkError;

	private JsonTypeInfo<GetLinkError.Database>? _Database;

	private JsonTypeInfo<GetLinkError.DatabaseMessage>? _DatabaseMessage;

	private JsonTypeInfo<LinkResponse>? _LinkResponse;

	private JsonTypeInfo<string>? _String;

	private static readonly JsonSerializerOptions s_defaultOptions;

	private const BindingFlags InstanceMemberBindingFlags = BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic;

	private static readonly JsonEncodedText PropName_message;

	private static readonly JsonEncodedText PropName_kefir_id;

	public JsonTypeInfo<GetLinkError> GetLinkError => null;

	public JsonTypeInfo<GetLinkError.Database> Database => null;

	public JsonTypeInfo<GetLinkError.DatabaseMessage> DatabaseMessage => null;

	public JsonTypeInfo<LinkResponse> LinkResponse => null;

	public JsonTypeInfo<string> String => null;

	public static GetLinkContext Default { get; }

	protected override JsonSerializerOptions? GeneratedSerializerOptions { get; }

	private JsonTypeInfo<GetLinkError> Create_GetLinkError(JsonSerializerOptions options)
	{
		return null;
	}

	private static JsonPropertyInfo[] GetLinkErrorPropInit(JsonSerializerOptions options)
	{
		return null;
	}

	private JsonTypeInfo<GetLinkError.Database> Create_Database(JsonSerializerOptions options)
	{
		return null;
	}

	private static JsonPropertyInfo[] DatabasePropInit(JsonSerializerOptions options)
	{
		return null;
	}

	private void DatabaseSerializeHandler(Utf8JsonWriter writer, GetLinkError.Database? value)
	{
	}

	private static JsonParameterInfoValues[] DatabaseCtorParamInit()
	{
		return null;
	}

	private JsonTypeInfo<GetLinkError.DatabaseMessage> Create_DatabaseMessage(JsonSerializerOptions options)
	{
		return null;
	}

	private JsonTypeInfo<LinkResponse> Create_LinkResponse(JsonSerializerOptions options)
	{
		return null;
	}

	private static JsonPropertyInfo[] LinkResponsePropInit(JsonSerializerOptions options)
	{
		return null;
	}

	private void LinkResponseSerializeHandler(Utf8JsonWriter writer, LinkResponse? value)
	{
	}

	private static JsonParameterInfoValues[] LinkResponseCtorParamInit()
	{
		return null;
	}

	private JsonTypeInfo<string> Create_String(JsonSerializerOptions options)
	{
		return null;
	}

	public GetLinkContext()
		: base(null)
	{
	}

	public GetLinkContext(JsonSerializerOptions options)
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
