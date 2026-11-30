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
	[JsonSerializable(typeof(LegacyResponse))]
	[JsonSerializable(typeof(LegacyError))]
	[GeneratedCode("System.Text.Json.SourceGeneration", "10.0.14.27113")]
	public class LegacyContext : JsonSerializerContext, IJsonTypeInfoResolver
	{
		[System.Runtime.CompilerServices.Nullable(new byte[] { 2, 1 })]
		private JsonTypeInfo<LegacyError> _LegacyError;

		[System.Runtime.CompilerServices.Nullable(new byte[] { 2, 1 })]
		private JsonTypeInfo<LegacyError.Database> _Database;

		[System.Runtime.CompilerServices.Nullable(2)]
		private JsonTypeInfo<LegacyError.DatabaseMessage> _DatabaseMessage;

		[System.Runtime.CompilerServices.Nullable(new byte[] { 2, 1 })]
		private JsonTypeInfo<LegacyError.LegacyAuth> _LegacyAuth;

		[System.Runtime.CompilerServices.Nullable(2)]
		private JsonTypeInfo<LegacyError.LegacyAuthMessage> _LegacyAuthMessage;

		[System.Runtime.CompilerServices.Nullable(2)]
		private JsonTypeInfo<LegacyError.MigratedAccount> _MigratedAccount;

		[System.Runtime.CompilerServices.Nullable(new byte[] { 2, 1 })]
		private JsonTypeInfo<LegacyError.RepeatedMigration> _RepeatedMigration;

		[System.Runtime.CompilerServices.Nullable(new byte[] { 2, 1 })]
		private JsonTypeInfo<LegacyResponse> _LegacyResponse;

		[System.Runtime.CompilerServices.Nullable(new byte[] { 2, 1 })]
		private JsonTypeInfo<string> _String;

		private static readonly JsonSerializerOptions s_defaultOptions;

		private const BindingFlags InstanceMemberBindingFlags = BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic;

		[CompilerGenerated]
		private static readonly LegacyContext _003CDefault_003Ek__BackingField;

		[System.Runtime.CompilerServices.Nullable(2)]
		[CompilerGenerated]
		private readonly JsonSerializerOptions _003CGeneratedSerializerOptions_003Ek__BackingField;

		private static readonly JsonEncodedText PropName_message;

		private static readonly JsonEncodedText PropName_account;

		private static readonly JsonEncodedText PropName_auth_token;

		[System.Runtime.CompilerServices.Nullable(0)]
		public JsonTypeInfo<LegacyError> LegacyError
		{
			[System.Runtime.CompilerServices.NullableContext(0)]
			get
			{
				return null;
			}
		}

		[System.Runtime.CompilerServices.Nullable(0)]
		public JsonTypeInfo<LegacyError.Database> Database
		{
			[System.Runtime.CompilerServices.NullableContext(0)]
			get
			{
				return null;
			}
		}

		[System.Runtime.CompilerServices.Nullable(0)]
		public JsonTypeInfo<LegacyError.DatabaseMessage> DatabaseMessage
		{
			[System.Runtime.CompilerServices.NullableContext(0)]
			get
			{
				return null;
			}
		}

		[System.Runtime.CompilerServices.Nullable(0)]
		public JsonTypeInfo<LegacyError.LegacyAuth> LegacyAuth
		{
			[System.Runtime.CompilerServices.NullableContext(0)]
			get
			{
				return null;
			}
		}

		[System.Runtime.CompilerServices.Nullable(0)]
		public JsonTypeInfo<LegacyError.LegacyAuthMessage> LegacyAuthMessage
		{
			[System.Runtime.CompilerServices.NullableContext(0)]
			get
			{
				return null;
			}
		}

		[System.Runtime.CompilerServices.Nullable(0)]
		public JsonTypeInfo<LegacyError.MigratedAccount> MigratedAccount
		{
			[System.Runtime.CompilerServices.NullableContext(0)]
			get
			{
				return null;
			}
		}

		[System.Runtime.CompilerServices.Nullable(0)]
		public JsonTypeInfo<LegacyError.RepeatedMigration> RepeatedMigration
		{
			[System.Runtime.CompilerServices.NullableContext(0)]
			get
			{
				return null;
			}
		}

		[System.Runtime.CompilerServices.Nullable(0)]
		public JsonTypeInfo<LegacyResponse> LegacyResponse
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

		public static LegacyContext Default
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

		private void DatabaseSerializeHandler(Utf8JsonWriter writer, [System.Runtime.CompilerServices.Nullable(2)] LegacyError.Database value)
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

		private void LegacyAuthSerializeHandler(Utf8JsonWriter writer, [System.Runtime.CompilerServices.Nullable(2)] LegacyError.LegacyAuth value)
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

		private void RepeatedMigrationSerializeHandler(Utf8JsonWriter writer, [System.Runtime.CompilerServices.Nullable(2)] LegacyError.RepeatedMigration value)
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

		private void LegacyResponseSerializeHandler(Utf8JsonWriter writer, [System.Runtime.CompilerServices.Nullable(2)] LegacyResponse value)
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
