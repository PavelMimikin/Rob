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
[JsonSerializable(typeof(GameResponse))]
[JsonSerializable(typeof(GameError))]
[GeneratedCode("System.Text.Json.SourceGeneration", "10.0.14.27113")]
public class GameContext : JsonSerializerContext, IJsonTypeInfoResolver
{
	private JsonTypeInfo<GameError>? _GameError;

	private JsonTypeInfo<GameError.Database>? _Database;

	private JsonTypeInfo<GameError.DatabaseMessage>? _DatabaseMessage;

	private JsonTypeInfo<GameError.Deactivated>? _Deactivated;

	private JsonTypeInfo<GameError.GameServer>? _GameServer;

	private JsonTypeInfo<GameError.GameServerMessage>? _GameServerMessage;

	private JsonTypeInfo<GameResponse>? _GameResponse;

	private JsonTypeInfo<int>? _Int32;

	private JsonTypeInfo<string>? _String;

	private JsonTypeInfo<ushort>? _UInt16;

	private static readonly JsonSerializerOptions s_defaultOptions;

	private const BindingFlags InstanceMemberBindingFlags = BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic;

	private static readonly JsonEncodedText PropName_message;

	private static readonly JsonEncodedText PropName_reason;

	private static readonly JsonEncodedText PropName_uid;

	private static readonly JsonEncodedText PropName_token;

	private static readonly JsonEncodedText PropName_host;

	private static readonly JsonEncodedText PropName_port;

	public JsonTypeInfo<GameError> GameError => null;

	public JsonTypeInfo<GameError.Database> Database => null;

	public JsonTypeInfo<GameError.DatabaseMessage> DatabaseMessage => null;

	public JsonTypeInfo<GameError.Deactivated> Deactivated => null;

	public JsonTypeInfo<GameError.GameServer> GameServer => null;

	public JsonTypeInfo<GameError.GameServerMessage> GameServerMessage => null;

	public JsonTypeInfo<GameResponse> GameResponse => null;

	public JsonTypeInfo<int> Int32 => null;

	public JsonTypeInfo<string> String => null;

	public JsonTypeInfo<ushort> UInt16 => null;

	public static GameContext Default { get; }

	protected override JsonSerializerOptions? GeneratedSerializerOptions { get; }

	private JsonTypeInfo<GameError> Create_GameError(JsonSerializerOptions options)
	{
		return null;
	}

	private static JsonPropertyInfo[] GameErrorPropInit(JsonSerializerOptions options)
	{
		return null;
	}

	private JsonTypeInfo<GameError.Database> Create_Database(JsonSerializerOptions options)
	{
		return null;
	}

	private static JsonPropertyInfo[] DatabasePropInit(JsonSerializerOptions options)
	{
		return null;
	}

	private void DatabaseSerializeHandler(Utf8JsonWriter writer, GameError.Database? value)
	{
	}

	private static JsonParameterInfoValues[] DatabaseCtorParamInit()
	{
		return null;
	}

	private JsonTypeInfo<GameError.DatabaseMessage> Create_DatabaseMessage(JsonSerializerOptions options)
	{
		return null;
	}

	private JsonTypeInfo<GameError.Deactivated> Create_Deactivated(JsonSerializerOptions options)
	{
		return null;
	}

	private static JsonPropertyInfo[] DeactivatedPropInit(JsonSerializerOptions options)
	{
		return null;
	}

	private void DeactivatedSerializeHandler(Utf8JsonWriter writer, GameError.Deactivated? value)
	{
	}

	private static JsonParameterInfoValues[] DeactivatedCtorParamInit()
	{
		return null;
	}

	private JsonTypeInfo<GameError.GameServer> Create_GameServer(JsonSerializerOptions options)
	{
		return null;
	}

	private static JsonPropertyInfo[] GameServerPropInit(JsonSerializerOptions options)
	{
		return null;
	}

	private void GameServerSerializeHandler(Utf8JsonWriter writer, GameError.GameServer? value)
	{
	}

	private static JsonParameterInfoValues[] GameServerCtorParamInit()
	{
		return null;
	}

	private JsonTypeInfo<GameError.GameServerMessage> Create_GameServerMessage(JsonSerializerOptions options)
	{
		return null;
	}

	private JsonTypeInfo<GameResponse> Create_GameResponse(JsonSerializerOptions options)
	{
		return null;
	}

	private static JsonPropertyInfo[] GameResponsePropInit(JsonSerializerOptions options)
	{
		return null;
	}

	private void GameResponseSerializeHandler(Utf8JsonWriter writer, GameResponse? value)
	{
	}

	private static JsonParameterInfoValues[] GameResponseCtorParamInit()
	{
		return null;
	}

	private JsonTypeInfo<int> Create_Int32(JsonSerializerOptions options)
	{
		return null;
	}

	private JsonTypeInfo<string> Create_String(JsonSerializerOptions options)
	{
		return null;
	}

	private JsonTypeInfo<ushort> Create_UInt16(JsonSerializerOptions options)
	{
		return null;
	}

	public GameContext()
		: base(null)
	{
	}

	public GameContext(JsonSerializerOptions options)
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
