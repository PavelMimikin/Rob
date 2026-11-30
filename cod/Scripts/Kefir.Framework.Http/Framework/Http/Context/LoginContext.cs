using System;
using System.CodeDom.Compiler;
using System.Reflection;
using System.Runtime.CompilerServices;
using System.Text.Json;
using System.Text.Json.Serialization;
using System.Text.Json.Serialization.Metadata;
using Framework.Http.Dto.Error;
using Framework.Http.Dto.Request;
using Framework.Http.Dto.Response;

namespace Framework.Http.Context
{
	[System.Runtime.CompilerServices.NullableContext(1)]
	[System.Runtime.CompilerServices.Nullable(0)]
	[JsonSourceGenerationOptions(AllowOutOfOrderMetadataProperties = true)]
	[JsonSerializable(typeof(Credentials))]
	[JsonSerializable(typeof(LoginResponse))]
	[JsonSerializable(typeof(LoginError))]
	[GeneratedCode("System.Text.Json.SourceGeneration", "10.0.14.27113")]
	public class LoginContext : JsonSerializerContext, IJsonTypeInfoResolver
	{
		[System.Runtime.CompilerServices.Nullable(2)]
		private JsonTypeInfo<bool> _Boolean;

		[System.Runtime.CompilerServices.Nullable(new byte[] { 2, 1 })]
		private JsonTypeInfo<LoginError> _LoginError;

		[System.Runtime.CompilerServices.Nullable(new byte[] { 2, 1 })]
		private JsonTypeInfo<LoginError.Authorization> _Authorization;

		[System.Runtime.CompilerServices.Nullable(2)]
		private JsonTypeInfo<LoginError.AuthorizationMessage> _AuthorizationMessage;

		[System.Runtime.CompilerServices.Nullable(new byte[] { 2, 1 })]
		private JsonTypeInfo<LoginError.Database> _Database;

		[System.Runtime.CompilerServices.Nullable(2)]
		private JsonTypeInfo<LoginError.DatabaseMessage> _DatabaseMessage;

		[System.Runtime.CompilerServices.Nullable(new byte[] { 2, 1 })]
		private JsonTypeInfo<Credentials> _Credentials;

		[System.Runtime.CompilerServices.Nullable(new byte[] { 2, 1 })]
		private JsonTypeInfo<LoginResponse> _LoginResponse;

		[System.Runtime.CompilerServices.Nullable(new byte[] { 2, 1 })]
		private JsonTypeInfo<string> _String;

		private static readonly JsonSerializerOptions s_defaultOptions;

		private const BindingFlags InstanceMemberBindingFlags = BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic;

		[CompilerGenerated]
		private static readonly LoginContext _003CDefault_003Ek__BackingField;

		[System.Runtime.CompilerServices.Nullable(2)]
		[CompilerGenerated]
		private readonly JsonSerializerOptions _003CGeneratedSerializerOptions_003Ek__BackingField;

		private static readonly JsonEncodedText PropName_message;

		private static readonly JsonEncodedText PropName_jwt;

		private static readonly JsonEncodedText PropName_auth_token;

		private static readonly JsonEncodedText PropName_new_user;

		[System.Runtime.CompilerServices.Nullable(0)]
		public JsonTypeInfo<bool> Boolean
		{
			[System.Runtime.CompilerServices.NullableContext(0)]
			get
			{
				return null;
			}
		}

		[System.Runtime.CompilerServices.Nullable(0)]
		public JsonTypeInfo<LoginError> LoginError
		{
			[System.Runtime.CompilerServices.NullableContext(0)]
			get
			{
				return null;
			}
		}

		[System.Runtime.CompilerServices.Nullable(0)]
		public JsonTypeInfo<LoginError.Authorization> Authorization
		{
			[System.Runtime.CompilerServices.NullableContext(0)]
			get
			{
				return null;
			}
		}

		[System.Runtime.CompilerServices.Nullable(0)]
		public JsonTypeInfo<LoginError.AuthorizationMessage> AuthorizationMessage
		{
			[System.Runtime.CompilerServices.NullableContext(0)]
			get
			{
				return null;
			}
		}

		[System.Runtime.CompilerServices.Nullable(0)]
		public JsonTypeInfo<LoginError.Database> Database
		{
			[System.Runtime.CompilerServices.NullableContext(0)]
			get
			{
				return null;
			}
		}

		[System.Runtime.CompilerServices.Nullable(0)]
		public JsonTypeInfo<LoginError.DatabaseMessage> DatabaseMessage
		{
			[System.Runtime.CompilerServices.NullableContext(0)]
			get
			{
				return null;
			}
		}

		[System.Runtime.CompilerServices.Nullable(0)]
		public JsonTypeInfo<Credentials> Credentials
		{
			[System.Runtime.CompilerServices.NullableContext(0)]
			get
			{
				return null;
			}
		}

		[System.Runtime.CompilerServices.Nullable(0)]
		public JsonTypeInfo<LoginResponse> LoginResponse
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

		public static LoginContext Default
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

		private void AuthorizationSerializeHandler(Utf8JsonWriter writer, [System.Runtime.CompilerServices.Nullable(2)] LoginError.Authorization value)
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

		private void DatabaseSerializeHandler(Utf8JsonWriter writer, [System.Runtime.CompilerServices.Nullable(2)] LoginError.Database value)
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

		private void CredentialsSerializeHandler(Utf8JsonWriter writer, [System.Runtime.CompilerServices.Nullable(2)] Credentials value)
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

		private void LoginResponseSerializeHandler(Utf8JsonWriter writer, [System.Runtime.CompilerServices.Nullable(2)] LoginResponse value)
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
