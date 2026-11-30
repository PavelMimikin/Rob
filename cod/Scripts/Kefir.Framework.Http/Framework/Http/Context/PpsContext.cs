using System;
using System.CodeDom.Compiler;
using System.Reflection;
using System.Runtime.CompilerServices;
using System.Text.Json;
using System.Text.Json.Serialization;
using System.Text.Json.Serialization.Metadata;
using Framework.Http.Dto.Error;
using Framework.Http.Dto.Request.Receipt;

namespace Framework.Http.Context
{
	[System.Runtime.CompilerServices.NullableContext(1)]
	[System.Runtime.CompilerServices.Nullable(0)]
	[JsonSourceGenerationOptions(AllowOutOfOrderMetadataProperties = true)]
	[JsonSerializable(typeof(AppleAppStoreJwtReceipt))]
	[JsonSerializable(typeof(GooglePlayReceipt))]
	[JsonSerializable(typeof(SteamReceipt))]
	[JsonSerializable(typeof(SamsungReceipt))]
	[JsonSerializable(typeof(TestReceipt))]
	[JsonSerializable(typeof(ReceiptError))]
	[GeneratedCode("System.Text.Json.SourceGeneration", "10.0.14.27113")]
	public class PpsContext : JsonSerializerContext, IJsonTypeInfoResolver
	{
		[System.Runtime.CompilerServices.Nullable(2)]
		private JsonTypeInfo<double> _Double;

		[System.Runtime.CompilerServices.Nullable(new byte[] { 2, 1 })]
		private JsonTypeInfo<ReceiptError> _ReceiptError;

		[System.Runtime.CompilerServices.Nullable(new byte[] { 2, 1 })]
		private JsonTypeInfo<ReceiptError.Database> _Database;

		[System.Runtime.CompilerServices.Nullable(2)]
		private JsonTypeInfo<ReceiptError.DatabaseMessage> _DatabaseMessage;

		[System.Runtime.CompilerServices.Nullable(new byte[] { 2, 1 })]
		private JsonTypeInfo<ReceiptError.GameServer> _GameServer;

		[System.Runtime.CompilerServices.Nullable(2)]
		private JsonTypeInfo<ReceiptError.GameServerMessage> _GameServerMessage;

		[System.Runtime.CompilerServices.Nullable(new byte[] { 2, 1 })]
		private JsonTypeInfo<ReceiptError.Receipt> _Receipt;

		[System.Runtime.CompilerServices.Nullable(2)]
		private JsonTypeInfo<ReceiptError.ReceiptMessage> _ReceiptMessage;

		[System.Runtime.CompilerServices.Nullable(new byte[] { 2, 1 })]
		private JsonTypeInfo<AppleAppStoreJwtReceipt> _AppleAppStoreJwtReceipt;

		[System.Runtime.CompilerServices.Nullable(new byte[] { 2, 1 })]
		private JsonTypeInfo<GooglePlayReceipt> _GooglePlayReceipt;

		[System.Runtime.CompilerServices.Nullable(new byte[] { 2, 1 })]
		private JsonTypeInfo<SamsungReceipt> _SamsungReceipt;

		[System.Runtime.CompilerServices.Nullable(new byte[] { 2, 1 })]
		private JsonTypeInfo<SteamReceipt> _SteamReceipt;

		[System.Runtime.CompilerServices.Nullable(new byte[] { 2, 1 })]
		private JsonTypeInfo<TestReceipt> _TestReceipt;

		[System.Runtime.CompilerServices.Nullable(2)]
		private JsonTypeInfo<int> _Int32;

		[System.Runtime.CompilerServices.Nullable(2)]
		private JsonTypeInfo<long> _Int64;

		[System.Runtime.CompilerServices.Nullable(new byte[] { 2, 1 })]
		private JsonTypeInfo<string> _String;

		[System.Runtime.CompilerServices.Nullable(2)]
		private JsonTypeInfo<uint> _UInt32;

		[System.Runtime.CompilerServices.Nullable(2)]
		private JsonTypeInfo<ulong> _UInt64;

		private static readonly JsonSerializerOptions s_defaultOptions;

		private const BindingFlags InstanceMemberBindingFlags = BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic;

		[CompilerGenerated]
		private static readonly PpsContext _003CDefault_003Ek__BackingField;

		[System.Runtime.CompilerServices.Nullable(2)]
		[CompilerGenerated]
		private readonly JsonSerializerOptions _003CGeneratedSerializerOptions_003Ek__BackingField;

		private static readonly JsonEncodedText PropName_message;

		private static readonly JsonEncodedText PropName_payload;

		private static readonly JsonEncodedText PropName_virtual_item_id;

		private static readonly JsonEncodedText PropName_json;

		private static readonly JsonEncodedText PropName_signature;

		private static readonly JsonEncodedText PropName_price;

		private static readonly JsonEncodedText PropName_currency;

		private static readonly JsonEncodedText PropName_purchase_id;

		private static readonly JsonEncodedText PropName_item_id;

		private static readonly JsonEncodedText PropName_order_id;

		private static readonly JsonEncodedText PropName_transaction_id;

		private static readonly JsonEncodedText PropName_payment_id;

		private static readonly JsonEncodedText PropName_quantity;

		private static readonly JsonEncodedText PropName_purchase_time;

		[System.Runtime.CompilerServices.Nullable(0)]
		public JsonTypeInfo<double> Double
		{
			[System.Runtime.CompilerServices.NullableContext(0)]
			get
			{
				return null;
			}
		}

		[System.Runtime.CompilerServices.Nullable(0)]
		public JsonTypeInfo<ReceiptError> ReceiptError
		{
			[System.Runtime.CompilerServices.NullableContext(0)]
			get
			{
				return null;
			}
		}

		[System.Runtime.CompilerServices.Nullable(0)]
		public JsonTypeInfo<ReceiptError.Database> Database
		{
			[System.Runtime.CompilerServices.NullableContext(0)]
			get
			{
				return null;
			}
		}

		[System.Runtime.CompilerServices.Nullable(0)]
		public JsonTypeInfo<ReceiptError.DatabaseMessage> DatabaseMessage
		{
			[System.Runtime.CompilerServices.NullableContext(0)]
			get
			{
				return null;
			}
		}

		[System.Runtime.CompilerServices.Nullable(0)]
		public JsonTypeInfo<ReceiptError.GameServer> GameServer
		{
			[System.Runtime.CompilerServices.NullableContext(0)]
			get
			{
				return null;
			}
		}

		[System.Runtime.CompilerServices.Nullable(0)]
		public JsonTypeInfo<ReceiptError.GameServerMessage> GameServerMessage
		{
			[System.Runtime.CompilerServices.NullableContext(0)]
			get
			{
				return null;
			}
		}

		[System.Runtime.CompilerServices.Nullable(0)]
		public JsonTypeInfo<ReceiptError.Receipt> Receipt
		{
			[System.Runtime.CompilerServices.NullableContext(0)]
			get
			{
				return null;
			}
		}

		[System.Runtime.CompilerServices.Nullable(0)]
		public JsonTypeInfo<ReceiptError.ReceiptMessage> ReceiptMessage
		{
			[System.Runtime.CompilerServices.NullableContext(0)]
			get
			{
				return null;
			}
		}

		[System.Runtime.CompilerServices.Nullable(0)]
		public JsonTypeInfo<AppleAppStoreJwtReceipt> AppleAppStoreJwtReceipt
		{
			[System.Runtime.CompilerServices.NullableContext(0)]
			get
			{
				return null;
			}
		}

		[System.Runtime.CompilerServices.Nullable(0)]
		public JsonTypeInfo<GooglePlayReceipt> GooglePlayReceipt
		{
			[System.Runtime.CompilerServices.NullableContext(0)]
			get
			{
				return null;
			}
		}

		[System.Runtime.CompilerServices.Nullable(0)]
		public JsonTypeInfo<SamsungReceipt> SamsungReceipt
		{
			[System.Runtime.CompilerServices.NullableContext(0)]
			get
			{
				return null;
			}
		}

		[System.Runtime.CompilerServices.Nullable(0)]
		public JsonTypeInfo<SteamReceipt> SteamReceipt
		{
			[System.Runtime.CompilerServices.NullableContext(0)]
			get
			{
				return null;
			}
		}

		[System.Runtime.CompilerServices.Nullable(0)]
		public JsonTypeInfo<TestReceipt> TestReceipt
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
		public JsonTypeInfo<long> Int64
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
		public JsonTypeInfo<uint> UInt32
		{
			[System.Runtime.CompilerServices.NullableContext(0)]
			get
			{
				return null;
			}
		}

		[System.Runtime.CompilerServices.Nullable(0)]
		public JsonTypeInfo<ulong> UInt64
		{
			[System.Runtime.CompilerServices.NullableContext(0)]
			get
			{
				return null;
			}
		}

		public static PpsContext Default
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

		private JsonTypeInfo<double> Create_Double(JsonSerializerOptions options)
		{
			return null;
		}

		private JsonTypeInfo<ReceiptError> Create_ReceiptError(JsonSerializerOptions options)
		{
			return null;
		}

		private static JsonPropertyInfo[] ReceiptErrorPropInit(JsonSerializerOptions options)
		{
			return null;
		}

		private JsonTypeInfo<ReceiptError.Database> Create_Database(JsonSerializerOptions options)
		{
			return null;
		}

		private static JsonPropertyInfo[] DatabasePropInit(JsonSerializerOptions options)
		{
			return null;
		}

		private void DatabaseSerializeHandler(Utf8JsonWriter writer, [System.Runtime.CompilerServices.Nullable(2)] ReceiptError.Database value)
		{
		}

		private static JsonParameterInfoValues[] DatabaseCtorParamInit()
		{
			return null;
		}

		private JsonTypeInfo<ReceiptError.DatabaseMessage> Create_DatabaseMessage(JsonSerializerOptions options)
		{
			return null;
		}

		private JsonTypeInfo<ReceiptError.GameServer> Create_GameServer(JsonSerializerOptions options)
		{
			return null;
		}

		private static JsonPropertyInfo[] GameServerPropInit(JsonSerializerOptions options)
		{
			return null;
		}

		private void GameServerSerializeHandler(Utf8JsonWriter writer, [System.Runtime.CompilerServices.Nullable(2)] ReceiptError.GameServer value)
		{
		}

		private static JsonParameterInfoValues[] GameServerCtorParamInit()
		{
			return null;
		}

		private JsonTypeInfo<ReceiptError.GameServerMessage> Create_GameServerMessage(JsonSerializerOptions options)
		{
			return null;
		}

		private JsonTypeInfo<ReceiptError.Receipt> Create_Receipt(JsonSerializerOptions options)
		{
			return null;
		}

		private static JsonPropertyInfo[] ReceiptPropInit(JsonSerializerOptions options)
		{
			return null;
		}

		private void ReceiptSerializeHandler(Utf8JsonWriter writer, [System.Runtime.CompilerServices.Nullable(2)] ReceiptError.Receipt value)
		{
		}

		private static JsonParameterInfoValues[] ReceiptCtorParamInit()
		{
			return null;
		}

		private JsonTypeInfo<ReceiptError.ReceiptMessage> Create_ReceiptMessage(JsonSerializerOptions options)
		{
			return null;
		}

		private JsonTypeInfo<AppleAppStoreJwtReceipt> Create_AppleAppStoreJwtReceipt(JsonSerializerOptions options)
		{
			return null;
		}

		private static JsonPropertyInfo[] AppleAppStoreJwtReceiptPropInit(JsonSerializerOptions options)
		{
			return null;
		}

		private void AppleAppStoreJwtReceiptSerializeHandler(Utf8JsonWriter writer, [System.Runtime.CompilerServices.Nullable(2)] AppleAppStoreJwtReceipt value)
		{
		}

		private static JsonParameterInfoValues[] AppleAppStoreJwtReceiptCtorParamInit()
		{
			return null;
		}

		private JsonTypeInfo<GooglePlayReceipt> Create_GooglePlayReceipt(JsonSerializerOptions options)
		{
			return null;
		}

		private static JsonPropertyInfo[] GooglePlayReceiptPropInit(JsonSerializerOptions options)
		{
			return null;
		}

		private void GooglePlayReceiptSerializeHandler(Utf8JsonWriter writer, [System.Runtime.CompilerServices.Nullable(2)] GooglePlayReceipt value)
		{
		}

		private static JsonParameterInfoValues[] GooglePlayReceiptCtorParamInit()
		{
			return null;
		}

		private JsonTypeInfo<SamsungReceipt> Create_SamsungReceipt(JsonSerializerOptions options)
		{
			return null;
		}

		private static JsonPropertyInfo[] SamsungReceiptPropInit(JsonSerializerOptions options)
		{
			return null;
		}

		private void SamsungReceiptSerializeHandler(Utf8JsonWriter writer, [System.Runtime.CompilerServices.Nullable(2)] SamsungReceipt value)
		{
		}

		private static JsonParameterInfoValues[] SamsungReceiptCtorParamInit()
		{
			return null;
		}

		private JsonTypeInfo<SteamReceipt> Create_SteamReceipt(JsonSerializerOptions options)
		{
			return null;
		}

		private static JsonPropertyInfo[] SteamReceiptPropInit(JsonSerializerOptions options)
		{
			return null;
		}

		private void SteamReceiptSerializeHandler(Utf8JsonWriter writer, [System.Runtime.CompilerServices.Nullable(2)] SteamReceipt value)
		{
		}

		private static JsonParameterInfoValues[] SteamReceiptCtorParamInit()
		{
			return null;
		}

		private JsonTypeInfo<TestReceipt> Create_TestReceipt(JsonSerializerOptions options)
		{
			return null;
		}

		private static JsonPropertyInfo[] TestReceiptPropInit(JsonSerializerOptions options)
		{
			return null;
		}

		private void TestReceiptSerializeHandler(Utf8JsonWriter writer, [System.Runtime.CompilerServices.Nullable(2)] TestReceipt value)
		{
		}

		private static JsonParameterInfoValues[] TestReceiptCtorParamInit()
		{
			return null;
		}

		private JsonTypeInfo<int> Create_Int32(JsonSerializerOptions options)
		{
			return null;
		}

		private JsonTypeInfo<long> Create_Int64(JsonSerializerOptions options)
		{
			return null;
		}

		private JsonTypeInfo<string> Create_String(JsonSerializerOptions options)
		{
			return null;
		}

		private JsonTypeInfo<uint> Create_UInt32(JsonSerializerOptions options)
		{
			return null;
		}

		private JsonTypeInfo<ulong> Create_UInt64(JsonSerializerOptions options)
		{
			return null;
		}

		public PpsContext()
			: base(null)
		{
		}

		public PpsContext(JsonSerializerOptions options)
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
