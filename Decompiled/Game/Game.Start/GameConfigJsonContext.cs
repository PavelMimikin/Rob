using System;
using System.CodeDom.Compiler;
using System.Collections.Generic;
using System.Reflection;
using System.Text.Json;
using System.Text.Json.Serialization;
using System.Text.Json.Serialization.Metadata;

namespace Game.Start;

[JsonSourceGenerationOptions(AllowTrailingCommas = true)]
[JsonSerializable(typeof(GameConfigDto))]
[JsonSerializable(typeof(Dictionary<string, List<string>>), TypeInfoPropertyName = "ProxyHosts")]
[GeneratedCode("System.Text.Json.SourceGeneration", "10.0.14.27113")]
internal class GameConfigJsonContext : JsonSerializerContext, IJsonTypeInfoResolver
{
	private JsonTypeInfo<bool>? _Boolean;

	private JsonTypeInfo<bool?>? _NullableBoolean;

	private JsonTypeInfo<GameConfigDto>? _GameConfigDto;

	private JsonTypeInfo<PlatformConfigDto>? _PlatformConfigDto;

	private JsonTypeInfo<Dictionary<string, PlatformConfigDto>>? _DictionaryStringPlatformConfigDto;

	private JsonTypeInfo<Dictionary<string, List<string>>>? _ProxyHosts;

	private JsonTypeInfo<List<string>>? _ListString;

	private JsonTypeInfo<int>? _Int32;

	private JsonTypeInfo<int?>? _NullableInt32;

	private JsonTypeInfo<string>? _String;

	private static readonly JsonSerializerOptions s_defaultOptions;

	private const BindingFlags InstanceMemberBindingFlags = BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic;

	private static readonly JsonEncodedText PropName_server_urls;

	private static readonly JsonEncodedText PropName_regions;

	private static readonly JsonEncodedText PropName_maintenance_window;

	private static readonly JsonEncodedText PropName_platforms;

	private static readonly JsonEncodedText PropName_authorization_privacy_policy_url;

	private static readonly JsonEncodedText PropName_game_support_url;

	private static readonly JsonEncodedText PropName_steam_ops_urls;

	private static readonly JsonEncodedText PropName_references;

	private static readonly JsonEncodedText PropName_references_hash;

	private static readonly JsonEncodedText PropName_performance_monitoring;

	private static readonly JsonEncodedText PropName_tpm_ek_timeout_ms;

	private static readonly JsonEncodedText PropName_client_id;

	private static readonly JsonEncodedText PropName_client_secret;

	private static readonly JsonEncodedText PropName_proxy_config_urls;

	private static readonly JsonEncodedText PropName_dev_mode;

	private static readonly JsonEncodedText PropName_min_build_number;

	public JsonTypeInfo<bool> Boolean => null;

	public JsonTypeInfo<bool?> NullableBoolean => null;

	public JsonTypeInfo<GameConfigDto> GameConfigDto => null;

	public JsonTypeInfo<PlatformConfigDto> PlatformConfigDto => null;

	public JsonTypeInfo<Dictionary<string, PlatformConfigDto>> DictionaryStringPlatformConfigDto => null;

	public JsonTypeInfo<Dictionary<string, List<string>>> ProxyHosts => null;

	public JsonTypeInfo<List<string>> ListString => null;

	public JsonTypeInfo<int> Int32 => null;

	public JsonTypeInfo<int?> NullableInt32 => null;

	public JsonTypeInfo<string> String => null;

	public static GameConfigJsonContext Default { get; }

	protected override JsonSerializerOptions? GeneratedSerializerOptions { get; }

	private JsonTypeInfo<bool> Create_Boolean(JsonSerializerOptions options)
	{
		return null;
	}

	private JsonTypeInfo<bool?> Create_NullableBoolean(JsonSerializerOptions options)
	{
		return null;
	}

	private JsonTypeInfo<GameConfigDto> Create_GameConfigDto(JsonSerializerOptions options)
	{
		return null;
	}

	private static JsonPropertyInfo[] GameConfigDtoPropInit(JsonSerializerOptions options)
	{
		return null;
	}

	private void GameConfigDtoSerializeHandler(Utf8JsonWriter writer, GameConfigDto? value)
	{
	}

	private JsonTypeInfo<PlatformConfigDto> Create_PlatformConfigDto(JsonSerializerOptions options)
	{
		return null;
	}

	private static JsonPropertyInfo[] PlatformConfigDtoPropInit(JsonSerializerOptions options)
	{
		return null;
	}

	private void PlatformConfigDtoSerializeHandler(Utf8JsonWriter writer, PlatformConfigDto? value)
	{
	}

	private JsonTypeInfo<Dictionary<string, PlatformConfigDto>> Create_DictionaryStringPlatformConfigDto(JsonSerializerOptions options)
	{
		return null;
	}

	private void DictionaryStringPlatformConfigDtoSerializeHandler(Utf8JsonWriter writer, Dictionary<string, PlatformConfigDto>? value)
	{
	}

	private JsonTypeInfo<Dictionary<string, List<string>>> Create_ProxyHosts(JsonSerializerOptions options)
	{
		return null;
	}

	private void ProxyHostsSerializeHandler(Utf8JsonWriter writer, Dictionary<string, List<string>>? value)
	{
	}

	private JsonTypeInfo<List<string>> Create_ListString(JsonSerializerOptions options)
	{
		return null;
	}

	private void ListStringSerializeHandler(Utf8JsonWriter writer, List<string>? value)
	{
	}

	private JsonTypeInfo<int> Create_Int32(JsonSerializerOptions options)
	{
		return null;
	}

	private JsonTypeInfo<int?> Create_NullableInt32(JsonSerializerOptions options)
	{
		return null;
	}

	private JsonTypeInfo<string> Create_String(JsonSerializerOptions options)
	{
		return null;
	}

	public GameConfigJsonContext()
		: base(null)
	{
	}

	public GameConfigJsonContext(JsonSerializerOptions options)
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
