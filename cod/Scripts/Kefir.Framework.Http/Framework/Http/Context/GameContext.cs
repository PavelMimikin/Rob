using System;
using System.CodeDom.Compiler;
using System.Reflection;
using System.Runtime.CompilerServices;
using System.Text.Json;
using System.Text.Json.Serialization;
using System.Text.Json.Serialization.Metadata;
using Framework.Http.Dto.Error;
using Framework.Http.Dto.Response;

namespace Framework.Http.Context
{
	[System.Runtime.CompilerServices.NullableContext(1)]
	[System.Runtime.CompilerServices.Nullable(0)]
	[JsonSourceGenerationOptions(AllowOutOfOrderMetadataProperties = true)]
	[JsonSerializable(typeof(GameResponse))]
	[JsonSerializable(typeof(GameError))]
	[GeneratedCode("System.Text.Json.SourceGeneration", "10.0.14.27113")]
	public class GameContext : JsonSerializerContext, IJsonTypeInfoResolver
	{
		[System.Runtime.CompilerServices.Nullable(new byte[] { 2, 1 })]
		private JsonTypeInfo<GameError> _GameError;

		[System.Runtime.CompilerServices.Nullable(new byte[] { 2, 1 })]
		private JsonTypeInfo<GameError.Database> _Database;

		[System.Runtime.CompilerServices.Nullable(2)]
		private JsonTypeInfo<GameError.DatabaseMessage> _DatabaseMessage;

		[System.Runtime.CompilerServices.Nullable(new byte[] { 2, 1 })]
		private JsonTypeInfo<GameError.Deactivated> _Deactivated;

		[System.Runtime.CompilerServices.Nullable(new byte[] { 2, 1 })]
		private JsonTypeInfo<GameError.GameServer> _GameServer;

		[System.Runtime.CompilerServices.Nullable(2)]
		private JsonTypeInfo<GameError.GameServerMessage> _GameServerMessage;

		[System.Runtime.CompilerServices.Nullable(new byte[] { 2, 1 })]
		private JsonTypeInfo<GameResponse> _GameResponse;

		[System.Runtime.CompilerServices.Nullable(2)]
		private JsonTypeInfo<int> _Int32;

		[System.Runtime.CompilerServices.Nullable(new byte[] { 2, 1 })]
		private JsonTypeInfo<string> _String;

		[System.Runtime.CompilerServices.Nullable(2)]
		private JsonTypeInfo<ushort> _UInt16;

		private static readonly JsonSerializerOptions s_defaultOptions;

		private const BindingFlags InstanceMemberBindingFlags = BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic;

		[CompilerGenerated]
		private static readonly GameContext _003CDefault_003Ek__BackingField;

		[System.Runtime.CompilerServices.Nullable(2)]
		[CompilerGenerated]
		private readonly JsonSerializerOptions _003CGeneratedSerializerOptions_003Ek__BackingField;

		private static readonly JsonEncodedText PropName_message;

		private static readonly JsonEncodedText PropName_reason;

		private static readonly JsonEncodedText PropName_uid;

		private static readonly JsonEncodedText PropName_token;

		private static readonly JsonEncodedText PropName_host;

		private static readonly JsonEncodedText PropName_port;

		[System.Runtime.CompilerServices.Nullable(0)]
		public JsonTypeInfo<GameError> GameError
		{
			[System.Runtime.CompilerServices.NullableContext(0)]
			get
			{
				return null;
			}
		}

		[System.Runtime.CompilerServices.Nullable(0)]
		public JsonTypeInfo<GameError.Database> Database
		{
			[System.Runtime.CompilerServices.NullableContext(0)]
			get
			{
				return null;
			}
		}

		[System.Runtime.CompilerServices.Nullable(0)]
		public JsonTypeInfo<GameError.DatabaseMessage> DatabaseMessage
		{
			[System.Runtime.CompilerServices.NullableContext(0)]
			get
			{
				return null;
			}
		}

		[System.Runtime.CompilerServices.Nullable(0)]
		public JsonTypeInfo<GameError.Deactivated> Deactivated
		{
			[System.Runtime.CompilerServices.NullableContext(0)]
			get
			{
				return null;
			}
		}

		[System.Runtime.CompilerServices.Nullable(0)]
		public JsonTypeInfo<GameError.GameServer> GameServer
		{
			[System.Runtime.CompilerServices.NullableContext(0)]
			get
			{
				return null;
			}
		}

		[System.Runtime.CompilerServices.Nullable(0)]
		public JsonTypeInfo<GameError.GameServerMessage> GameServerMessage
		{
			[System.Runtime.CompilerServices.NullableContext(0)]
			get
			{
				return null;
			}
		}

		[System.Runtime.CompilerServices.Nullable(0)]
		public JsonTypeInfo<GameResponse> GameResponse
		{
			[System.Runtime.CompilerServices.NullableContext(0)]
			get
			{
				return null;
			}
		}

		[System.Runtime.CompilerServices.Nullable(0)]
		public JsonTypeInfo<int> Int32
		{
			[System.Runtime.CompilerServices.NullableContext(0)]
			get
			{
				return null;
			}
		}

		[System.Runtime.CompilerServices.Nullable(0)]
		public JsonTypeInfo<string> String
		{
			[System.Runtime.CompilerServices.NullableContext(0)]
			get
			{
				return null;
			}
		}

		[System.Runtime.CompilerServices.Nullable(0)]
		public JsonTypeInfo<ushort> UInt16
		{
			[System.Runtime.CompilerServices.NullableContext(0)]
			get
			{
				return null;
			}
		}

		public static GameContext Default
		{
			[CompilerGenerated]
			get
			{
				return _003CDefault_003Ek__BackingField;
			}
		}

		[System.Runtime.CompilerServices.Nullable(2)]
		protected override JsonSerializerOptions GeneratedSerializerOptions
		{
			[System.Runtime.CompilerServices.NullableContext(2)]
			[CompilerGenerated]
			get
			{
				return _003CGeneratedSerializerOptions_003Ek__BackingField;
			}
		}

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

		private void DatabaseSerializeHandler(Utf8JsonWriter writer, [System.Runtime.CompilerServices.Nullable(2)] GameError.Database value)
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

		private void DeactivatedSerializeHandler(Utf8JsonWriter writer, [System.Runtime.CompilerServices.Nullable(2)] GameError.Deactivated value)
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

		private void GameServerSerializeHandler(Utf8JsonWriter writer, [System.Runtime.CompilerServices.Nullable(2)] GameError.GameServer value)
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

		private void GameResponseSerializeHandler(Utf8JsonWriter writer, [System.Runtime.CompilerServices.Nullable(2)] GameResponse value)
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

		private static bool TryGetTypeInfoForRuntimeCustomConverter<TJsonMetadataType>(JsonSerializerOptions options, out JsonTypeInfo<TJsonMetadataType> jsonTypeInfo)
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
}
