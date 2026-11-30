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
	[JsonSerializable(typeof(ForwardTokenResponse))]
	[JsonSerializable(typeof(ForwardTokenError))]
	[GeneratedCode("System.Text.Json.SourceGeneration", "10.0.14.27113")]
	public class ForwardTokenContext : JsonSerializerContext, IJsonTypeInfoResolver
	{
		[System.Runtime.CompilerServices.Nullable(new byte[] { 2, 1 })]
		private JsonTypeInfo<ForwardTokenError> _ForwardTokenError;

		[System.Runtime.CompilerServices.Nullable(new byte[] { 2, 1 })]
		private JsonTypeInfo<ForwardTokenError.Database> _Database;

		[System.Runtime.CompilerServices.Nullable(2)]
		private JsonTypeInfo<ForwardTokenError.DatabaseMessage> _DatabaseMessage;

		[System.Runtime.CompilerServices.Nullable(new byte[] { 2, 1 })]
		private JsonTypeInfo<ForwardTokenError.Token> _Token;

		[System.Runtime.CompilerServices.Nullable(2)]
		private JsonTypeInfo<ForwardTokenError.TokenMessage> _TokenMessage;

		[System.Runtime.CompilerServices.Nullable(new byte[] { 2, 1 })]
		private JsonTypeInfo<ForwardTokenResponse> _ForwardTokenResponse;

		[System.Runtime.CompilerServices.Nullable(new byte[] { 2, 1 })]
		private JsonTypeInfo<string> _String;

		private static readonly JsonSerializerOptions s_defaultOptions;

		private const BindingFlags InstanceMemberBindingFlags = BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic;

		[CompilerGenerated]
		private static readonly ForwardTokenContext _003CDefault_003Ek__BackingField;

		[System.Runtime.CompilerServices.Nullable(2)]
		[CompilerGenerated]
		private readonly JsonSerializerOptions _003CGeneratedSerializerOptions_003Ek__BackingField;

		private static readonly JsonEncodedText PropName_message;

		private static readonly JsonEncodedText PropName_token;

		[System.Runtime.CompilerServices.Nullable(0)]
		public JsonTypeInfo<ForwardTokenError> ForwardTokenError
		{
			[System.Runtime.CompilerServices.NullableContext(0)]
			get
			{
				return null;
			}
		}

		[System.Runtime.CompilerServices.Nullable(0)]
		public JsonTypeInfo<ForwardTokenError.Database> Database
		{
			[System.Runtime.CompilerServices.NullableContext(0)]
			get
			{
				return null;
			}
		}

		[System.Runtime.CompilerServices.Nullable(0)]
		public JsonTypeInfo<ForwardTokenError.DatabaseMessage> DatabaseMessage
		{
			[System.Runtime.CompilerServices.NullableContext(0)]
			get
			{
				return null;
			}
		}

		[System.Runtime.CompilerServices.Nullable(0)]
		public JsonTypeInfo<ForwardTokenError.Token> Token
		{
			[System.Runtime.CompilerServices.NullableContext(0)]
			get
			{
				return null;
			}
		}

		[System.Runtime.CompilerServices.Nullable(0)]
		public JsonTypeInfo<ForwardTokenError.TokenMessage> TokenMessage
		{
			[System.Runtime.CompilerServices.NullableContext(0)]
			get
			{
				return null;
			}
		}

		[System.Runtime.CompilerServices.Nullable(0)]
		public JsonTypeInfo<ForwardTokenResponse> ForwardTokenResponse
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

		public static ForwardTokenContext Default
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

		private JsonTypeInfo<ForwardTokenError> Create_ForwardTokenError(JsonSerializerOptions options)
		{
			return null;
		}

		private static JsonPropertyInfo[] ForwardTokenErrorPropInit(JsonSerializerOptions options)
		{
			return null;
		}

		private JsonTypeInfo<ForwardTokenError.Database> Create_Database(JsonSerializerOptions options)
		{
			return null;
		}

		private static JsonPropertyInfo[] DatabasePropInit(JsonSerializerOptions options)
		{
			return null;
		}

		private void DatabaseSerializeHandler(Utf8JsonWriter writer, [System.Runtime.CompilerServices.Nullable(2)] ForwardTokenError.Database value)
		{
		}

		private static JsonParameterInfoValues[] DatabaseCtorParamInit()
		{
			return null;
		}

		private JsonTypeInfo<ForwardTokenError.DatabaseMessage> Create_DatabaseMessage(JsonSerializerOptions options)
		{
			return null;
		}

		private JsonTypeInfo<ForwardTokenError.Token> Create_Token(JsonSerializerOptions options)
		{
			return null;
		}

		private static JsonPropertyInfo[] TokenPropInit(JsonSerializerOptions options)
		{
			return null;
		}

		private void TokenSerializeHandler(Utf8JsonWriter writer, [System.Runtime.CompilerServices.Nullable(2)] ForwardTokenError.Token value)
		{
		}

		private static JsonParameterInfoValues[] TokenCtorParamInit()
		{
			return null;
		}

		private JsonTypeInfo<ForwardTokenError.TokenMessage> Create_TokenMessage(JsonSerializerOptions options)
		{
			return null;
		}

		private JsonTypeInfo<ForwardTokenResponse> Create_ForwardTokenResponse(JsonSerializerOptions options)
		{
			return null;
		}

		private static JsonPropertyInfo[] ForwardTokenResponsePropInit(JsonSerializerOptions options)
		{
			return null;
		}

		private void ForwardTokenResponseSerializeHandler(Utf8JsonWriter writer, [System.Runtime.CompilerServices.Nullable(2)] ForwardTokenResponse value)
		{
		}

		private static JsonParameterInfoValues[] ForwardTokenResponseCtorParamInit()
		{
			return null;
		}

		private JsonTypeInfo<string> Create_String(JsonSerializerOptions options)
		{
			return null;
		}

		public ForwardTokenContext()
			: base(null)
		{
		}

		public ForwardTokenContext(JsonSerializerOptions options)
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
