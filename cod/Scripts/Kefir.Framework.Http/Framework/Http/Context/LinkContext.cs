using System;
using System.CodeDom.Compiler;
using System.Reflection;
using System.Runtime.CompilerServices;
using System.Text.Json;
using System.Text.Json.Serialization;
using System.Text.Json.Serialization.Metadata;
using Framework.Http.Dto.Error;
using Framework.Http.Dto.Request;

namespace Framework.Http.Context
{
	[System.Runtime.CompilerServices.NullableContext(1)]
	[System.Runtime.CompilerServices.Nullable(0)]
	[JsonSourceGenerationOptions(AllowOutOfOrderMetadataProperties = true)]
	[JsonSerializable(typeof(Credentials))]
	[JsonSerializable(typeof(LinkError))]
	[GeneratedCode("System.Text.Json.SourceGeneration", "10.0.14.27113")]
	public class LinkContext : JsonSerializerContext, IJsonTypeInfoResolver
	{
		[System.Runtime.CompilerServices.Nullable(new byte[] { 2, 1 })]
		private JsonTypeInfo<LinkError> _LinkError;

		[System.Runtime.CompilerServices.Nullable(new byte[] { 2, 1 })]
		private JsonTypeInfo<LinkError.Authorization> _Authorization;

		[System.Runtime.CompilerServices.Nullable(2)]
		private JsonTypeInfo<LinkError.AuthorizationMessage> _AuthorizationMessage;

		[System.Runtime.CompilerServices.Nullable(new byte[] { 2, 1 })]
		private JsonTypeInfo<LinkError.Database> _Database;

		[System.Runtime.CompilerServices.Nullable(2)]
		private JsonTypeInfo<LinkError.DatabaseMessage> _DatabaseMessage;

		[System.Runtime.CompilerServices.Nullable(new byte[] { 2, 1 })]
		private JsonTypeInfo<Credentials> _Credentials;

		[System.Runtime.CompilerServices.Nullable(new byte[] { 2, 1 })]
		private JsonTypeInfo<string> _String;

		private static readonly JsonSerializerOptions s_defaultOptions;

		private const BindingFlags InstanceMemberBindingFlags = BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic;

		[CompilerGenerated]
		private static readonly LinkContext _003CDefault_003Ek__BackingField;

		[System.Runtime.CompilerServices.Nullable(2)]
		[CompilerGenerated]
		private readonly JsonSerializerOptions _003CGeneratedSerializerOptions_003Ek__BackingField;

		private static readonly JsonEncodedText PropName_message;

		private static readonly JsonEncodedText PropName_jwt;

		[System.Runtime.CompilerServices.Nullable(0)]
		public JsonTypeInfo<LinkError> LinkError
		{
			[System.Runtime.CompilerServices.NullableContext(0)]
			get
			{
				return null;
			}
		}

		[System.Runtime.CompilerServices.Nullable(0)]
		public JsonTypeInfo<LinkError.Authorization> Authorization
		{
			[System.Runtime.CompilerServices.NullableContext(0)]
			get
			{
				return null;
			}
		}

		[System.Runtime.CompilerServices.Nullable(0)]
		public JsonTypeInfo<LinkError.AuthorizationMessage> AuthorizationMessage
		{
			[System.Runtime.CompilerServices.NullableContext(0)]
			get
			{
				return null;
			}
		}

		[System.Runtime.CompilerServices.Nullable(0)]
		public JsonTypeInfo<LinkError.Database> Database
		{
			[System.Runtime.CompilerServices.NullableContext(0)]
			get
			{
				return null;
			}
		}

		[System.Runtime.CompilerServices.Nullable(0)]
		public JsonTypeInfo<LinkError.DatabaseMessage> DatabaseMessage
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
		public JsonTypeInfo<string> String
		{
			[System.Runtime.CompilerServices.NullableContext(0)]
			get
			{
				return null;
			}
		}

		public static LinkContext Default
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

		private void AuthorizationSerializeHandler(Utf8JsonWriter writer, [System.Runtime.CompilerServices.Nullable(2)] LinkError.Authorization value)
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

		private void DatabaseSerializeHandler(Utf8JsonWriter writer, [System.Runtime.CompilerServices.Nullable(2)] LinkError.Database value)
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

		private void CredentialsSerializeHandler(Utf8JsonWriter writer, [System.Runtime.CompilerServices.Nullable(2)] Credentials value)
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
