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
	[JsonSerializable(typeof(LinkResponse))]
	[JsonSerializable(typeof(GetLinkError))]
	[GeneratedCode("System.Text.Json.SourceGeneration", "10.0.14.27113")]
	public class GetLinkContext : JsonSerializerContext, IJsonTypeInfoResolver
	{
		[System.Runtime.CompilerServices.Nullable(new byte[] { 2, 1 })]
		private JsonTypeInfo<GetLinkError> _GetLinkError;

		[System.Runtime.CompilerServices.Nullable(new byte[] { 2, 1 })]
		private JsonTypeInfo<GetLinkError.Database> _Database;

		[System.Runtime.CompilerServices.Nullable(2)]
		private JsonTypeInfo<GetLinkError.DatabaseMessage> _DatabaseMessage;

		[System.Runtime.CompilerServices.Nullable(new byte[] { 2, 1 })]
		private JsonTypeInfo<LinkResponse> _LinkResponse;

		[System.Runtime.CompilerServices.Nullable(new byte[] { 2, 1 })]
		private JsonTypeInfo<string> _String;

		private static readonly JsonSerializerOptions s_defaultOptions;

		private const BindingFlags InstanceMemberBindingFlags = BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic;

		[CompilerGenerated]
		private static readonly GetLinkContext _003CDefault_003Ek__BackingField;

		[System.Runtime.CompilerServices.Nullable(2)]
		[CompilerGenerated]
		private readonly JsonSerializerOptions _003CGeneratedSerializerOptions_003Ek__BackingField;

		private static readonly JsonEncodedText PropName_message;

		private static readonly JsonEncodedText PropName_kefir_id;

		[System.Runtime.CompilerServices.Nullable(0)]
		public JsonTypeInfo<GetLinkError> GetLinkError
		{
			[System.Runtime.CompilerServices.NullableContext(0)]
			get
			{
				return null;
			}
		}

		[System.Runtime.CompilerServices.Nullable(0)]
		public JsonTypeInfo<GetLinkError.Database> Database
		{
			[System.Runtime.CompilerServices.NullableContext(0)]
			get
			{
				return null;
			}
		}

		[System.Runtime.CompilerServices.Nullable(0)]
		public JsonTypeInfo<GetLinkError.DatabaseMessage> DatabaseMessage
		{
			[System.Runtime.CompilerServices.NullableContext(0)]
			get
			{
				return null;
			}
		}

		[System.Runtime.CompilerServices.Nullable(0)]
		public JsonTypeInfo<LinkResponse> LinkResponse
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

		public static GetLinkContext Default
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

		private void DatabaseSerializeHandler(Utf8JsonWriter writer, [System.Runtime.CompilerServices.Nullable(2)] GetLinkError.Database value)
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

		private void LinkResponseSerializeHandler(Utf8JsonWriter writer, [System.Runtime.CompilerServices.Nullable(2)] LinkResponse value)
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
