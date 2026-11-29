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
[JsonSerializable(typeof(LegacyResponse))]
[JsonSerializable(typeof(LegacyError))]
[GeneratedCode("System.Text.Json.SourceGeneration", "10.0.14.27113")]
public class LegacyContext : JsonSerializerContext, IJsonTypeInfoResolver
{
	private JsonTypeInfo<LegacyError>? _LegacyError;

	private JsonTypeInfo<LegacyError.Database>? _Database;

	private JsonTypeInfo<LegacyError.DatabaseMessage>? _DatabaseMessage;

	private JsonTypeInfo<LegacyError.LegacyAuth>? _LegacyAuth;

	private JsonTypeInfo<LegacyError.LegacyAuthMessage>? _LegacyAuthMessage;

	private JsonTypeInfo<LegacyError.MigratedAccount>? _MigratedAccount;

	private JsonTypeInfo<LegacyError.RepeatedMigration>? _RepeatedMigration;

	private JsonTypeInfo<LegacyResponse>? _LegacyResponse;

	private JsonTypeInfo<string>? _String;

	private static readonly JsonSerializerOptions s_defaultOptions;

	private const BindingFlags InstanceMemberBindingFlags = BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic;

	private static readonly JsonEncodedText PropName_message;

	private static readonly JsonEncodedText PropName_account;

	private static readonly JsonEncodedText PropName_auth_token;

	public JsonTypeInfo<LegacyError> LegacyError => null;

	public JsonTypeInfo<LegacyError.Database> Database => null;

	public JsonTypeInfo<LegacyError.DatabaseMessage> DatabaseMessage => null;

	public JsonTypeInfo<LegacyError.LegacyAuth> LegacyAuth => null;

	public JsonTypeInfo<LegacyError.LegacyAuthMessage> LegacyAuthMessage => null;

	public JsonTypeInfo<LegacyError.MigratedAccount> MigratedAccount => null;

	public JsonTypeInfo<LegacyError.RepeatedMigration> RepeatedMigration => null;

	public JsonTypeInfo<LegacyResponse> LegacyResponse => null;

	public JsonTypeInfo<string> String => null;

	public static LegacyContext Default { get; }

	protected override JsonSerializerOptions? GeneratedSerializerOptions { get; }

	private JsonTypeInfo<LegacyError> Create_LegacyError(JsonSerializerOptions options)
	{
		return null;
	}

	private static JsonPropertyInfo[] LegacyErrorPropInit(JsonSerializerOptions options)
	{
		return null;
	}

	private JsonTypeInfo<LegacyError.Database> Create_Database(JsonSerializerOptions options)
	{
		return null;
	}

	private static JsonPropertyInfo[] DatabasePropInit(JsonSerializerOptions options)
	{
		return null;
	}

	private void DatabaseSerializeHandler(Utf8JsonWriter writer, LegacyError.Database? value)
	{
	}

	private static JsonParameterInfoValues[] DatabaseCtorParamInit()
	{
		return null;
	}

	private JsonTypeInfo<LegacyError.DatabaseMessage> Create_DatabaseMessage(JsonSerializerOptions options)
	{
		return null;
	}

	private JsonTypeInfo<LegacyError.LegacyAuth> Create_LegacyAuth(JsonSerializerOptions options)
	{
		return null;
	}

	private static JsonPropertyInfo[] LegacyAuthPropInit(JsonSerializerOptions options)
	{
		return null;
	}

	private void LegacyAuthSerializeHandler(Utf8JsonWriter writer, LegacyError.LegacyAuth? value)
	{
	}

	private static JsonParameterInfoValues[] LegacyAuthCtorParamInit()
	{
		return null;
	}

	private JsonTypeInfo<LegacyError.LegacyAuthMessage> Create_LegacyAuthMessage(JsonSerializerOptions options)
	{
		return null;
	}

	private JsonTypeInfo<LegacyError.MigratedAccount> Create_MigratedAccount(JsonSerializerOptions options)
	{
		return null;
	}

	private JsonTypeInfo<LegacyError.RepeatedMigration> Create_RepeatedMigration(JsonSerializerOptions options)
	{
		return null;
	}

	private static JsonPropertyInfo[] RepeatedMigrationPropInit(JsonSerializerOptions options)
	{
		return null;
	}

	private void RepeatedMigrationSerializeHandler(Utf8JsonWriter writer, LegacyError.RepeatedMigration? value)
	{
	}

	private static JsonParameterInfoValues[] RepeatedMigrationCtorParamInit()
	{
		return null;
	}

	private JsonTypeInfo<LegacyResponse> Create_LegacyResponse(JsonSerializerOptions options)
	{
		return null;
	}

	private static JsonPropertyInfo[] LegacyResponsePropInit(JsonSerializerOptions options)
	{
		return null;
	}

	private void LegacyResponseSerializeHandler(Utf8JsonWriter writer, LegacyResponse? value)
	{
	}

	private static JsonParameterInfoValues[] LegacyResponseCtorParamInit()
	{
		return null;
	}

	private JsonTypeInfo<string> Create_String(JsonSerializerOptions options)
	{
		return null;
	}

	public LegacyContext()
		: base(null)
	{
	}

	public LegacyContext(JsonSerializerOptions options)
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
