using System;
using System.CodeDom.Compiler;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using System.Text.Json;
using System.Text.Json.Serialization;
using System.Text.Json.Serialization.Metadata;

namespace Sentry.Internal.Extensions
{
	[NullableContext(1)]
	[Nullable(0)]
	[JsonSerializable(typeof(GrowableArray<int>))]
	[JsonSerializable(typeof(Dictionary<string, bool>))]
	[JsonSerializable(typeof(Dictionary<string, object>))]
	[GeneratedCode("System.Text.Json.SourceGeneration", "8.0.10.46610")]
	internal class SentryJsonContext : JsonSerializerContext, IJsonTypeInfoResolver
	{
		[Nullable(2)]
		private JsonTypeInfo<bool> _Boolean;

		[Nullable(new byte[] { 2, 0 })]
		private JsonTypeInfo<GrowableArray<int>> _GrowableArrayInt32;

		[Nullable(new byte[] { 2, 1, 1 })]
		private JsonTypeInfo<Dictionary<string, bool>> _DictionaryStringBoolean;

		[Nullable(new byte[] { 2, 1, 1, 1 })]
		private JsonTypeInfo<Dictionary<string, object>> _DictionaryStringObject;

		[Nullable(2)]
		private JsonTypeInfo<int> _Int32;

		[Nullable(new byte[] { 2, 1 })]
		private JsonTypeInfo<object> _Object;

		[Nullable(new byte[] { 2, 1 })]
		private JsonTypeInfo<string> _String;

		private static readonly JsonSerializerOptions s_defaultOptions;

		[CompilerGenerated]
		private static readonly SentryJsonContext _003CDefault_003Ek__BackingField;

		[Nullable(2)]
		[CompilerGenerated]
		private readonly JsonSerializerOptions _003CGeneratedSerializerOptions_003Ek__BackingField;

		public JsonTypeInfo<bool> Boolean
		{
			get
			{
				return null;
			}
		}

		[Nullable(new byte[] { 1, 0 })]
		public JsonTypeInfo<GrowableArray<int>> GrowableArrayInt32
		{
			get
			{
				return null;
			}
		}

		public JsonTypeInfo<Dictionary<string, bool>> DictionaryStringBoolean
		{
			get
			{
				return null;
			}
		}

		public JsonTypeInfo<Dictionary<string, object>> DictionaryStringObject
		{
			get
			{
				return null;
			}
		}

		public JsonTypeInfo<int> Int32
		{
			get
			{
				return null;
			}
		}

		public JsonTypeInfo<object> Object
		{
			get
			{
				return null;
			}
		}

		public JsonTypeInfo<string> String
		{
			get
			{
				return null;
			}
		}

		public static SentryJsonContext Default
		{
			[CompilerGenerated]
			get
			{
				return _003CDefault_003Ek__BackingField;
			}
		}

		[Nullable(2)]
		protected override JsonSerializerOptions GeneratedSerializerOptions
		{
			[NullableContext(2)]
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

		private JsonTypeInfo<GrowableArray<int>> Create_GrowableArrayInt32(JsonSerializerOptions options)
		{
			return null;
		}

		[NullableContext(0)]
		private void GrowableArrayInt32SerializeHandler([Nullable(1)] Utf8JsonWriter writer, GrowableArray<int> value)
		{
		}

		private JsonTypeInfo<Dictionary<string, bool>> Create_DictionaryStringBoolean(JsonSerializerOptions options)
		{
			return null;
		}

		private void DictionaryStringBooleanSerializeHandler(Utf8JsonWriter writer, [Nullable(new byte[] { 2, 1 })] Dictionary<string, bool> value)
		{
		}

		private JsonTypeInfo<Dictionary<string, object>> Create_DictionaryStringObject(JsonSerializerOptions options)
		{
			return null;
		}

		private JsonTypeInfo<int> Create_Int32(JsonSerializerOptions options)
		{
			return null;
		}

		private JsonTypeInfo<object> Create_Object(JsonSerializerOptions options)
		{
			return null;
		}

		private JsonTypeInfo<string> Create_String(JsonSerializerOptions options)
		{
			return null;
		}

		public SentryJsonContext()
		{
		}

		public SentryJsonContext(JsonSerializerOptions options)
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
