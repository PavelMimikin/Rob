using System;
using System.CodeDom.Compiler;
using System.Reflection;
using System.Runtime.CompilerServices;
using System.Text.Json;
using System.Text.Json.Serialization;
using System.Text.Json.Serialization.Metadata;
using Analytics.ClientEvents;
using Analytics.Converters;
using Analytics.GameStart;
using Analytics.Network;
using Analytics.Performance;

namespace Analytics
{
	[System.Runtime.CompilerServices.NullableContext(1)]
	[System.Runtime.CompilerServices.Nullable(0)]
	[JsonSourceGenerationOptions(Converters = new Type[]
	{
		typeof(NullAsEmptyStringConverter),
		typeof(ShortestFloatConverter)
	})]
	[JsonSerializable(typeof(ClientEventAnalyticsRequest))]
	[JsonSerializable(typeof(BattleFrequentDisconnectsPerformanceRequest))]
	[JsonSerializable(typeof(BattleInputsDeliveryPerformanceRequest))]
	[JsonSerializable(typeof(BattleReplicationPerformanceRequest))]
	[JsonSerializable(typeof(ChangeScenePerformanceRequest))]
	[JsonSerializable(typeof(ChangeSceneStartPerformanceRequest))]
	[JsonSerializable(typeof(DeviceInfoPerformanceRequest))]
	[JsonSerializable(typeof(EosProductUserIdPerformanceRequest))]
	[JsonSerializable(typeof(GraphicsSettingsPerformanceRequest))]
	[JsonSerializable(typeof(LocationFpsPerformanceRequest))]
	[JsonSerializable(typeof(NetworkPerformanceRequest))]
	[JsonSerializable(typeof(SpawnFpsPerformanceRequest))]
	[JsonSerializable(typeof(SpawnMemoryPerformanceRequest))]
	[JsonSerializable(typeof(StartGamePerformanceRequest))]
	[JsonSerializable(typeof(WwisePerformanceRequest))]
	[JsonSerializable(typeof(GameStartAnalyticsRequest))]
	[JsonSerializable(typeof(GameStartLoadBattleAnalyticsRequest))]
	[JsonSerializable(typeof(GameStartErrorAnalyticsRequest))]
	[JsonSerializable(typeof(HttpNetworkConnectAnalyticsRequest))]
	[JsonSerializable(typeof(HttpNetworkConnectErrorAnalyticsRequest))]
	[JsonSerializable(typeof(UdpNetworkConnectAnalyticsRequest))]
	[JsonSerializable(typeof(UdpNetworkConnectErrorAnalyticsRequest))]
	[GeneratedCode("System.Text.Json.SourceGeneration", "10.0.14.27113")]
	internal class AnalyticsJsonContext : JsonSerializerContext, IJsonTypeInfoResolver
	{
		[System.Runtime.CompilerServices.Nullable(2)]
		private JsonTypeInfo<bool> _Boolean;

		[System.Runtime.CompilerServices.Nullable(2)]
		private JsonTypeInfo<double> _Double;

		[System.Runtime.CompilerServices.Nullable(2)]
		private JsonTypeInfo<float> _Single;

		[System.Runtime.CompilerServices.Nullable(new byte[] { 2, 1 })]
		private JsonTypeInfo<ClientEventAnalyticsRequest> _ClientEventAnalyticsRequest;

		[System.Runtime.CompilerServices.Nullable(2)]
		private JsonTypeInfo<ClientEventTag> _ClientEventTag;

		[System.Runtime.CompilerServices.Nullable(new byte[] { 2, 1 })]
		private JsonTypeInfo<GameStartAnalyticsRequest> _GameStartAnalyticsRequest;

		[System.Runtime.CompilerServices.Nullable(new byte[] { 2, 1 })]
		private JsonTypeInfo<GameStartErrorAnalyticsRequest> _GameStartErrorAnalyticsRequest;

		[System.Runtime.CompilerServices.Nullable(new byte[] { 2, 1 })]
		private JsonTypeInfo<GameStartLoadBattleAnalyticsRequest> _GameStartLoadBattleAnalyticsRequest;

		[System.Runtime.CompilerServices.Nullable(2)]
		private JsonTypeInfo<GameStartStep> _GameStartStep;

		[System.Runtime.CompilerServices.Nullable(new byte[] { 2, 1 })]
		private JsonTypeInfo<HttpNetworkConnectAnalyticsRequest> _HttpNetworkConnectAnalyticsRequest;

		[System.Runtime.CompilerServices.Nullable(new byte[] { 2, 1 })]
		private JsonTypeInfo<HttpNetworkConnectErrorAnalyticsRequest> _HttpNetworkConnectErrorAnalyticsRequest;

		[System.Runtime.CompilerServices.Nullable(new byte[] { 2, 1 })]
		private JsonTypeInfo<UdpNetworkConnectAnalyticsRequest> _UdpNetworkConnectAnalyticsRequest;

		[System.Runtime.CompilerServices.Nullable(new byte[] { 2, 1 })]
		private JsonTypeInfo<UdpNetworkConnectErrorAnalyticsRequest> _UdpNetworkConnectErrorAnalyticsRequest;

		[System.Runtime.CompilerServices.Nullable(new byte[] { 2, 1 })]
		private JsonTypeInfo<BattleFrequentDisconnectsPerformanceRequest> _BattleFrequentDisconnectsPerformanceRequest;

		[System.Runtime.CompilerServices.Nullable(new byte[] { 2, 1 })]
		private JsonTypeInfo<BattleInputsDeliveryPerformanceRequest> _BattleInputsDeliveryPerformanceRequest;

		[System.Runtime.CompilerServices.Nullable(new byte[] { 2, 1 })]
		private JsonTypeInfo<BattleReplicationPerformanceRequest> _BattleReplicationPerformanceRequest;

		[System.Runtime.CompilerServices.Nullable(new byte[] { 2, 1 })]
		private JsonTypeInfo<ChangeScenePerformanceRequest> _ChangeScenePerformanceRequest;

		[System.Runtime.CompilerServices.Nullable(new byte[] { 2, 1 })]
		private JsonTypeInfo<ChangeSceneStartPerformanceRequest> _ChangeSceneStartPerformanceRequest;

		[System.Runtime.CompilerServices.Nullable(new byte[] { 2, 1 })]
		private JsonTypeInfo<DeviceInfoPerformanceRequest> _DeviceInfoPerformanceRequest;

		[System.Runtime.CompilerServices.Nullable(new byte[] { 2, 1 })]
		private JsonTypeInfo<EosProductUserIdPerformanceRequest> _EosProductUserIdPerformanceRequest;

		[System.Runtime.CompilerServices.Nullable(new byte[] { 2, 1 })]
		private JsonTypeInfo<GraphicsSettingsPerformanceRequest> _GraphicsSettingsPerformanceRequest;

		[System.Runtime.CompilerServices.Nullable(new byte[] { 2, 1 })]
		private JsonTypeInfo<LocationFpsPerformanceRequest> _LocationFpsPerformanceRequest;

		[System.Runtime.CompilerServices.Nullable(new byte[] { 2, 1 })]
		private JsonTypeInfo<NetworkPerformanceRequest> _NetworkPerformanceRequest;

		[System.Runtime.CompilerServices.Nullable(new byte[] { 2, 1 })]
		private JsonTypeInfo<SpawnFpsPerformanceRequest> _SpawnFpsPerformanceRequest;

		[System.Runtime.CompilerServices.Nullable(new byte[] { 2, 1 })]
		private JsonTypeInfo<SpawnMemoryPerformanceRequest> _SpawnMemoryPerformanceRequest;

		[System.Runtime.CompilerServices.Nullable(new byte[] { 2, 1 })]
		private JsonTypeInfo<StartGamePerformanceRequest> _StartGamePerformanceRequest;

		[System.Runtime.CompilerServices.Nullable(new byte[] { 2, 1 })]
		private JsonTypeInfo<WwisePerformanceRequest> _WwisePerformanceRequest;

		[System.Runtime.CompilerServices.Nullable(2)]
		private JsonTypeInfo<int> _Int32;

		[System.Runtime.CompilerServices.Nullable(2)]
		private JsonTypeInfo<long> _Int64;

		[System.Runtime.CompilerServices.Nullable(new byte[] { 2, 1 })]
		private JsonTypeInfo<string> _String;

		[System.Runtime.CompilerServices.Nullable(2)]
		private JsonTypeInfo<uint> _UInt32;

		private static readonly JsonSerializerOptions s_defaultOptions;

		private const BindingFlags InstanceMemberBindingFlags = BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic;

		[CompilerGenerated]
		private static readonly AnalyticsJsonContext _003CDefault_003Ek__BackingField;

		[System.Runtime.CompilerServices.Nullable(2)]
		[CompilerGenerated]
		private readonly JsonSerializerOptions _003CGeneratedSerializerOptions_003Ek__BackingField;

		private static readonly JsonEncodedText PropName_location;

		private static readonly JsonEncodedText PropName_tag;

		private static readonly JsonEncodedText PropName_authority;

		private static readonly JsonEncodedText PropName_label_1;

		private static readonly JsonEncodedText PropName_label_2;

		private static readonly JsonEncodedText PropName_tag_name;

		private static readonly JsonEncodedText PropName_eventtime;

		private static readonly JsonEncodedText PropName_platform;

		private static readonly JsonEncodedText PropName_game_version;

		private static readonly JsonEncodedText PropName_uid;

		private static readonly JsonEncodedText PropName_session_id;

		private static readonly JsonEncodedText PropName_device_id;

		private static readonly JsonEncodedText PropName_address;

		private static readonly JsonEncodedText PropName_connection_id;

		private static readonly JsonEncodedText PropName_error;

		private static readonly JsonEncodedText PropName_is_proxy;

		private static readonly JsonEncodedText PropName_label_3;

		private static readonly JsonEncodedText PropName_value_1;

		private static readonly JsonEncodedText PropName_value_2;

		private static readonly JsonEncodedText PropName_value_3;

		private static readonly JsonEncodedText PropName_x1;

		private static readonly JsonEncodedText PropName_dpi;

		private static readonly JsonEncodedText PropName_current_resolution_width;

		private static readonly JsonEncodedText PropName_current_resolution_height;

		private static readonly JsonEncodedText PropName_current_resolution_refresh_rate_ratio;

		private static readonly JsonEncodedText PropName_compute_sub_group_size;

		private static readonly JsonEncodedText PropName_constant_buffer_offset_alignment;

		private static readonly JsonEncodedText PropName_device_model;

		private static readonly JsonEncodedText PropName_device_unique_identifier;

		private static readonly JsonEncodedText PropName_graphics_device_id;

		private static readonly JsonEncodedText PropName_graphics_device_name;

		private static readonly JsonEncodedText PropName_graphics_device_type;

		private static readonly JsonEncodedText PropName_graphics_device_vendor;

		private static readonly JsonEncodedText PropName_graphics_device_vendor_id;

		private static readonly JsonEncodedText PropName_graphics_device_version;

		private static readonly JsonEncodedText PropName_graphics_memory_size;

		private static readonly JsonEncodedText PropName_graphics_shader_level;

		private static readonly JsonEncodedText PropName_has_hidden_surface_removal_on_gpu;

		private static readonly JsonEncodedText PropName_max_compute_buffer_inputs_compute;

		private static readonly JsonEncodedText PropName_max_compute_buffer_inputs_fragment;

		private static readonly JsonEncodedText PropName_max_compute_buffer_inputs_vertex;

		private static readonly JsonEncodedText PropName_max_graphics_buffer_size;

		private static readonly JsonEncodedText PropName_operating_system;

		private static readonly JsonEncodedText PropName_processor_count;

		private static readonly JsonEncodedText PropName_processor_frequency;

		private static readonly JsonEncodedText PropName_processor_type;

		private static readonly JsonEncodedText PropName_rendering_threading_mode;

		private static readonly JsonEncodedText PropName_supported_random_write_target_count;

		private static readonly JsonEncodedText PropName_supported_render_target_count;

		private static readonly JsonEncodedText PropName_supports_2d_array_textures;

		private static readonly JsonEncodedText PropName_supports_async_compute;

		private static readonly JsonEncodedText PropName_supports_async_gpu_readback;

		private static readonly JsonEncodedText PropName_supports_compute_shaders;

		private static readonly JsonEncodedText PropName_supports_cubemap_array_textures;

		private static readonly JsonEncodedText PropName_supports_indirect_arguments_buffer;

		private static readonly JsonEncodedText PropName_supports_instancing;

		private static readonly JsonEncodedText PropName_supports_motion_vectors;

		private static readonly JsonEncodedText PropName_supports_set_constant_buffer;

		private static readonly JsonEncodedText PropName_supports_store_and_resolve_action;

		private static readonly JsonEncodedText PropName_supports_tessellation_shaders;

		private static readonly JsonEncodedText PropName_system_memory_size;

		private static readonly JsonEncodedText PropName_unsupported_identifier;

		private static readonly JsonEncodedText PropName_uses_load_store_actions;

		private static readonly JsonEncodedText PropName_tpm_ek_status;

		private static readonly JsonEncodedText PropName_render_scale;

		private static readonly JsonEncodedText PropName_shadows_quality_preset_id;

		private static readonly JsonEncodedText PropName_additional_lights;

		private static readonly JsonEncodedText PropName_additional_shadows;

		private static readonly JsonEncodedText PropName_postprocessing;

		private static readonly JsonEncodedText PropName_vsync;

		private static readonly JsonEncodedText PropName_frame_rate;

		private static readonly JsonEncodedText PropName_depth_of_field;

		private static readonly JsonEncodedText PropName_lod_bias;

		private static readonly JsonEncodedText PropName_lod_cross_fade;

		private static readonly JsonEncodedText PropName_hdr;

		private static readonly JsonEncodedText PropName_hbao;

		private static readonly JsonEncodedText PropName_grass_quality_preset;

		private static readonly JsonEncodedText PropName_grass_visible_distance_factor_preset;

		private static readonly JsonEncodedText PropName_water_quality_preset;

		private static readonly JsonEncodedText PropName_screen_space_reflections;

		private static readonly JsonEncodedText PropName_auto_exposure;

		private static readonly JsonEncodedText PropName_motion_blur;

		private static readonly JsonEncodedText PropName_ui_blur;

		private static readonly JsonEncodedText PropName_full_screen;

		private static readonly JsonEncodedText PropName_resolution_width;

		private static readonly JsonEncodedText PropName_resolution_height;

		private static readonly JsonEncodedText PropName_setting_quality;

		private static readonly JsonEncodedText PropName_anisotropic_filtering;

		private static readonly JsonEncodedText PropName_streaming_mipmaps_memory_budget;

		private static readonly JsonEncodedText PropName_global_texture_mipmap_limit;

		private static readonly JsonEncodedText PropName_renderers_culling_preset;

		private static readonly JsonEncodedText PropName_anti_aliasing_mode;

		private static readonly JsonEncodedText PropName_total_cpu_avg;

		private static readonly JsonEncodedText PropName_total_cpu_max;

		private static readonly JsonEncodedText PropName_plugin_cpu_avg;

		private static readonly JsonEncodedText PropName_plugin_cpu_max;

		private static readonly JsonEncodedText PropName_physical_voices_avg;

		private static readonly JsonEncodedText PropName_physical_voices_max;

		private static readonly JsonEncodedText PropName_virtual_voices_avg;

		private static readonly JsonEncodedText PropName_virtual_voices_max;

		private static readonly JsonEncodedText PropName_total_voices_avg;

		private static readonly JsonEncodedText PropName_total_voices_max;

		private static readonly JsonEncodedText PropName_active_events_avg;

		private static readonly JsonEncodedText PropName_active_events_max;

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
		public JsonTypeInfo<double> Double
		{
			[System.Runtime.CompilerServices.NullableContext(0)]
			get
			{
				return null;
			}
		}

		[System.Runtime.CompilerServices.Nullable(0)]
		public JsonTypeInfo<float> Single
		{
			[System.Runtime.CompilerServices.NullableContext(0)]
			get
			{
				return null;
			}
		}

		[System.Runtime.CompilerServices.Nullable(0)]
		public JsonTypeInfo<ClientEventAnalyticsRequest> ClientEventAnalyticsRequest
		{
			[System.Runtime.CompilerServices.NullableContext(0)]
			get
			{
				return null;
			}
		}

		[System.Runtime.CompilerServices.Nullable(0)]
		public JsonTypeInfo<ClientEventTag> ClientEventTag
		{
			[System.Runtime.CompilerServices.NullableContext(0)]
			get
			{
				return null;
			}
		}

		[System.Runtime.CompilerServices.Nullable(0)]
		public JsonTypeInfo<GameStartAnalyticsRequest> GameStartAnalyticsRequest
		{
			[System.Runtime.CompilerServices.NullableContext(0)]
			get
			{
				return null;
			}
		}

		[System.Runtime.CompilerServices.Nullable(0)]
		public JsonTypeInfo<GameStartErrorAnalyticsRequest> GameStartErrorAnalyticsRequest
		{
			[System.Runtime.CompilerServices.NullableContext(0)]
			get
			{
				return null;
			}
		}

		[System.Runtime.CompilerServices.Nullable(0)]
		public JsonTypeInfo<GameStartLoadBattleAnalyticsRequest> GameStartLoadBattleAnalyticsRequest
		{
			[System.Runtime.CompilerServices.NullableContext(0)]
			get
			{
				return null;
			}
		}

		[System.Runtime.CompilerServices.Nullable(0)]
		public JsonTypeInfo<GameStartStep> GameStartStep
		{
			[System.Runtime.CompilerServices.NullableContext(0)]
			get
			{
				return null;
			}
		}

		[System.Runtime.CompilerServices.Nullable(0)]
		public JsonTypeInfo<HttpNetworkConnectAnalyticsRequest> HttpNetworkConnectAnalyticsRequest
		{
			[System.Runtime.CompilerServices.NullableContext(0)]
			get
			{
				return null;
			}
		}

		[System.Runtime.CompilerServices.Nullable(0)]
		public JsonTypeInfo<HttpNetworkConnectErrorAnalyticsRequest> HttpNetworkConnectErrorAnalyticsRequest
		{
			[System.Runtime.CompilerServices.NullableContext(0)]
			get
			{
				return null;
			}
		}

		[System.Runtime.CompilerServices.Nullable(0)]
		public JsonTypeInfo<UdpNetworkConnectAnalyticsRequest> UdpNetworkConnectAnalyticsRequest
		{
			[System.Runtime.CompilerServices.NullableContext(0)]
			get
			{
				return null;
			}
		}

		[System.Runtime.CompilerServices.Nullable(0)]
		public JsonTypeInfo<UdpNetworkConnectErrorAnalyticsRequest> UdpNetworkConnectErrorAnalyticsRequest
		{
			[System.Runtime.CompilerServices.NullableContext(0)]
			get
			{
				return null;
			}
		}

		[System.Runtime.CompilerServices.Nullable(0)]
		public JsonTypeInfo<BattleFrequentDisconnectsPerformanceRequest> BattleFrequentDisconnectsPerformanceRequest
		{
			[System.Runtime.CompilerServices.NullableContext(0)]
			get
			{
				return null;
			}
		}

		[System.Runtime.CompilerServices.Nullable(0)]
		public JsonTypeInfo<BattleInputsDeliveryPerformanceRequest> BattleInputsDeliveryPerformanceRequest
		{
			[System.Runtime.CompilerServices.NullableContext(0)]
			get
			{
				return null;
			}
		}

		[System.Runtime.CompilerServices.Nullable(0)]
		public JsonTypeInfo<BattleReplicationPerformanceRequest> BattleReplicationPerformanceRequest
		{
			[System.Runtime.CompilerServices.NullableContext(0)]
			get
			{
				return null;
			}
		}

		[System.Runtime.CompilerServices.Nullable(0)]
		public JsonTypeInfo<ChangeScenePerformanceRequest> ChangeScenePerformanceRequest
		{
			[System.Runtime.CompilerServices.NullableContext(0)]
			get
			{
				return null;
			}
		}

		[System.Runtime.CompilerServices.Nullable(0)]
		public JsonTypeInfo<ChangeSceneStartPerformanceRequest> ChangeSceneStartPerformanceRequest
		{
			[System.Runtime.CompilerServices.NullableContext(0)]
			get
			{
				return null;
			}
		}

		[System.Runtime.CompilerServices.Nullable(0)]
		public JsonTypeInfo<DeviceInfoPerformanceRequest> DeviceInfoPerformanceRequest
		{
			[System.Runtime.CompilerServices.NullableContext(0)]
			get
			{
				return null;
			}
		}

		[System.Runtime.CompilerServices.Nullable(0)]
		public JsonTypeInfo<EosProductUserIdPerformanceRequest> EosProductUserIdPerformanceRequest
		{
			[System.Runtime.CompilerServices.NullableContext(0)]
			get
			{
				return null;
			}
		}

		[System.Runtime.CompilerServices.Nullable(0)]
		public JsonTypeInfo<GraphicsSettingsPerformanceRequest> GraphicsSettingsPerformanceRequest
		{
			[System.Runtime.CompilerServices.NullableContext(0)]
			get
			{
				return null;
			}
		}

		[System.Runtime.CompilerServices.Nullable(0)]
		public JsonTypeInfo<LocationFpsPerformanceRequest> LocationFpsPerformanceRequest
		{
			[System.Runtime.CompilerServices.NullableContext(0)]
			get
			{
				return null;
			}
		}

		[System.Runtime.CompilerServices.Nullable(0)]
		public JsonTypeInfo<NetworkPerformanceRequest> NetworkPerformanceRequest
		{
			[System.Runtime.CompilerServices.NullableContext(0)]
			get
			{
				return null;
			}
		}

		[System.Runtime.CompilerServices.Nullable(0)]
		public JsonTypeInfo<SpawnFpsPerformanceRequest> SpawnFpsPerformanceRequest
		{
			[System.Runtime.CompilerServices.NullableContext(0)]
			get
			{
				return null;
			}
		}

		[System.Runtime.CompilerServices.Nullable(0)]
		public JsonTypeInfo<SpawnMemoryPerformanceRequest> SpawnMemoryPerformanceRequest
		{
			[System.Runtime.CompilerServices.NullableContext(0)]
			get
			{
				return null;
			}
		}

		[System.Runtime.CompilerServices.Nullable(0)]
		public JsonTypeInfo<StartGamePerformanceRequest> StartGamePerformanceRequest
		{
			[System.Runtime.CompilerServices.NullableContext(0)]
			get
			{
				return null;
			}
		}

		[System.Runtime.CompilerServices.Nullable(0)]
		public JsonTypeInfo<WwisePerformanceRequest> WwisePerformanceRequest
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

		public static AnalyticsJsonContext Default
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

		private JsonTypeInfo<double> Create_Double(JsonSerializerOptions options)
		{
			return null;
		}

		private JsonTypeInfo<float> Create_Single(JsonSerializerOptions options)
		{
			return null;
		}

		private JsonTypeInfo<ClientEventAnalyticsRequest> Create_ClientEventAnalyticsRequest(JsonSerializerOptions options)
		{
			return null;
		}

		private static JsonPropertyInfo[] ClientEventAnalyticsRequestPropInit(JsonSerializerOptions options)
		{
			return null;
		}

		private void ClientEventAnalyticsRequestSerializeHandler(Utf8JsonWriter writer, [System.Runtime.CompilerServices.Nullable(2)] ClientEventAnalyticsRequest value)
		{
		}

		private JsonTypeInfo<ClientEventTag> Create_ClientEventTag(JsonSerializerOptions options)
		{
			return null;
		}

		private JsonTypeInfo<GameStartAnalyticsRequest> Create_GameStartAnalyticsRequest(JsonSerializerOptions options)
		{
			return null;
		}

		private static JsonPropertyInfo[] GameStartAnalyticsRequestPropInit(JsonSerializerOptions options)
		{
			return null;
		}

		private static JsonParameterInfoValues[] GameStartAnalyticsRequestCtorParamInit()
		{
			return null;
		}

		private JsonTypeInfo<GameStartErrorAnalyticsRequest> Create_GameStartErrorAnalyticsRequest(JsonSerializerOptions options)
		{
			return null;
		}

		private static JsonPropertyInfo[] GameStartErrorAnalyticsRequestPropInit(JsonSerializerOptions options)
		{
			return null;
		}

		private static JsonParameterInfoValues[] GameStartErrorAnalyticsRequestCtorParamInit()
		{
			return null;
		}

		private JsonTypeInfo<GameStartLoadBattleAnalyticsRequest> Create_GameStartLoadBattleAnalyticsRequest(JsonSerializerOptions options)
		{
			return null;
		}

		private static JsonPropertyInfo[] GameStartLoadBattleAnalyticsRequestPropInit(JsonSerializerOptions options)
		{
			return null;
		}

		private static JsonParameterInfoValues[] GameStartLoadBattleAnalyticsRequestCtorParamInit()
		{
			return null;
		}

		private JsonTypeInfo<GameStartStep> Create_GameStartStep(JsonSerializerOptions options)
		{
			return null;
		}

		private JsonTypeInfo<HttpNetworkConnectAnalyticsRequest> Create_HttpNetworkConnectAnalyticsRequest(JsonSerializerOptions options)
		{
			return null;
		}

		private static JsonPropertyInfo[] HttpNetworkConnectAnalyticsRequestPropInit(JsonSerializerOptions options)
		{
			return null;
		}

		private void HttpNetworkConnectAnalyticsRequestSerializeHandler(Utf8JsonWriter writer, [System.Runtime.CompilerServices.Nullable(2)] HttpNetworkConnectAnalyticsRequest value)
		{
		}

		private static JsonParameterInfoValues[] HttpNetworkConnectAnalyticsRequestCtorParamInit()
		{
			return null;
		}

		private JsonTypeInfo<HttpNetworkConnectErrorAnalyticsRequest> Create_HttpNetworkConnectErrorAnalyticsRequest(JsonSerializerOptions options)
		{
			return null;
		}

		private static JsonPropertyInfo[] HttpNetworkConnectErrorAnalyticsRequestPropInit(JsonSerializerOptions options)
		{
			return null;
		}

		private void HttpNetworkConnectErrorAnalyticsRequestSerializeHandler(Utf8JsonWriter writer, [System.Runtime.CompilerServices.Nullable(2)] HttpNetworkConnectErrorAnalyticsRequest value)
		{
		}

		private static JsonParameterInfoValues[] HttpNetworkConnectErrorAnalyticsRequestCtorParamInit()
		{
			return null;
		}

		private JsonTypeInfo<UdpNetworkConnectAnalyticsRequest> Create_UdpNetworkConnectAnalyticsRequest(JsonSerializerOptions options)
		{
			return null;
		}

		private static JsonPropertyInfo[] UdpNetworkConnectAnalyticsRequestPropInit(JsonSerializerOptions options)
		{
			return null;
		}

		private void UdpNetworkConnectAnalyticsRequestSerializeHandler(Utf8JsonWriter writer, [System.Runtime.CompilerServices.Nullable(2)] UdpNetworkConnectAnalyticsRequest value)
		{
		}

		private static JsonParameterInfoValues[] UdpNetworkConnectAnalyticsRequestCtorParamInit()
		{
			return null;
		}

		private JsonTypeInfo<UdpNetworkConnectErrorAnalyticsRequest> Create_UdpNetworkConnectErrorAnalyticsRequest(JsonSerializerOptions options)
		{
			return null;
		}

		private static JsonPropertyInfo[] UdpNetworkConnectErrorAnalyticsRequestPropInit(JsonSerializerOptions options)
		{
			return null;
		}

		private void UdpNetworkConnectErrorAnalyticsRequestSerializeHandler(Utf8JsonWriter writer, [System.Runtime.CompilerServices.Nullable(2)] UdpNetworkConnectErrorAnalyticsRequest value)
		{
		}

		private static JsonParameterInfoValues[] UdpNetworkConnectErrorAnalyticsRequestCtorParamInit()
		{
			return null;
		}

		private JsonTypeInfo<BattleFrequentDisconnectsPerformanceRequest> Create_BattleFrequentDisconnectsPerformanceRequest(JsonSerializerOptions options)
		{
			return null;
		}

		private static JsonPropertyInfo[] BattleFrequentDisconnectsPerformanceRequestPropInit(JsonSerializerOptions options)
		{
			return null;
		}

		private void BattleFrequentDisconnectsPerformanceRequestSerializeHandler(Utf8JsonWriter writer, [System.Runtime.CompilerServices.Nullable(2)] BattleFrequentDisconnectsPerformanceRequest value)
		{
		}

		private static JsonParameterInfoValues[] BattleFrequentDisconnectsPerformanceRequestCtorParamInit()
		{
			return null;
		}

		private JsonTypeInfo<BattleInputsDeliveryPerformanceRequest> Create_BattleInputsDeliveryPerformanceRequest(JsonSerializerOptions options)
		{
			return null;
		}

		private static JsonPropertyInfo[] BattleInputsDeliveryPerformanceRequestPropInit(JsonSerializerOptions options)
		{
			return null;
		}

		private void BattleInputsDeliveryPerformanceRequestSerializeHandler(Utf8JsonWriter writer, [System.Runtime.CompilerServices.Nullable(2)] BattleInputsDeliveryPerformanceRequest value)
		{
		}

		private static JsonParameterInfoValues[] BattleInputsDeliveryPerformanceRequestCtorParamInit()
		{
			return null;
		}

		private JsonTypeInfo<BattleReplicationPerformanceRequest> Create_BattleReplicationPerformanceRequest(JsonSerializerOptions options)
		{
			return null;
		}

		private static JsonPropertyInfo[] BattleReplicationPerformanceRequestPropInit(JsonSerializerOptions options)
		{
			return null;
		}

		private void BattleReplicationPerformanceRequestSerializeHandler(Utf8JsonWriter writer, [System.Runtime.CompilerServices.Nullable(2)] BattleReplicationPerformanceRequest value)
		{
		}

		private static JsonParameterInfoValues[] BattleReplicationPerformanceRequestCtorParamInit()
		{
			return null;
		}

		private JsonTypeInfo<ChangeScenePerformanceRequest> Create_ChangeScenePerformanceRequest(JsonSerializerOptions options)
		{
			return null;
		}

		private static JsonPropertyInfo[] ChangeScenePerformanceRequestPropInit(JsonSerializerOptions options)
		{
			return null;
		}

		private void ChangeScenePerformanceRequestSerializeHandler(Utf8JsonWriter writer, [System.Runtime.CompilerServices.Nullable(2)] ChangeScenePerformanceRequest value)
		{
		}

		private static JsonParameterInfoValues[] ChangeScenePerformanceRequestCtorParamInit()
		{
			return null;
		}

		private JsonTypeInfo<ChangeSceneStartPerformanceRequest> Create_ChangeSceneStartPerformanceRequest(JsonSerializerOptions options)
		{
			return null;
		}

		private static JsonPropertyInfo[] ChangeSceneStartPerformanceRequestPropInit(JsonSerializerOptions options)
		{
			return null;
		}

		private void ChangeSceneStartPerformanceRequestSerializeHandler(Utf8JsonWriter writer, [System.Runtime.CompilerServices.Nullable(2)] ChangeSceneStartPerformanceRequest value)
		{
		}

		private static JsonParameterInfoValues[] ChangeSceneStartPerformanceRequestCtorParamInit()
		{
			return null;
		}

		private JsonTypeInfo<DeviceInfoPerformanceRequest> Create_DeviceInfoPerformanceRequest(JsonSerializerOptions options)
		{
			return null;
		}

		private static JsonPropertyInfo[] DeviceInfoPerformanceRequestPropInit(JsonSerializerOptions options)
		{
			return null;
		}

		private void DeviceInfoPerformanceRequestSerializeHandler(Utf8JsonWriter writer, [System.Runtime.CompilerServices.Nullable(2)] DeviceInfoPerformanceRequest value)
		{
		}

		private static JsonParameterInfoValues[] DeviceInfoPerformanceRequestCtorParamInit()
		{
			return null;
		}

		private JsonTypeInfo<EosProductUserIdPerformanceRequest> Create_EosProductUserIdPerformanceRequest(JsonSerializerOptions options)
		{
			return null;
		}

		private static JsonPropertyInfo[] EosProductUserIdPerformanceRequestPropInit(JsonSerializerOptions options)
		{
			return null;
		}

		private void EosProductUserIdPerformanceRequestSerializeHandler(Utf8JsonWriter writer, [System.Runtime.CompilerServices.Nullable(2)] EosProductUserIdPerformanceRequest value)
		{
		}

		private static JsonParameterInfoValues[] EosProductUserIdPerformanceRequestCtorParamInit()
		{
			return null;
		}

		private JsonTypeInfo<GraphicsSettingsPerformanceRequest> Create_GraphicsSettingsPerformanceRequest(JsonSerializerOptions options)
		{
			return null;
		}

		private static JsonPropertyInfo[] GraphicsSettingsPerformanceRequestPropInit(JsonSerializerOptions options)
		{
			return null;
		}

		private void GraphicsSettingsPerformanceRequestSerializeHandler(Utf8JsonWriter writer, [System.Runtime.CompilerServices.Nullable(2)] GraphicsSettingsPerformanceRequest value)
		{
		}

		private static JsonParameterInfoValues[] GraphicsSettingsPerformanceRequestCtorParamInit()
		{
			return null;
		}

		private JsonTypeInfo<LocationFpsPerformanceRequest> Create_LocationFpsPerformanceRequest(JsonSerializerOptions options)
		{
			return null;
		}

		private static JsonPropertyInfo[] LocationFpsPerformanceRequestPropInit(JsonSerializerOptions options)
		{
			return null;
		}

		private void LocationFpsPerformanceRequestSerializeHandler(Utf8JsonWriter writer, [System.Runtime.CompilerServices.Nullable(2)] LocationFpsPerformanceRequest value)
		{
		}

		private static JsonParameterInfoValues[] LocationFpsPerformanceRequestCtorParamInit()
		{
			return null;
		}

		private JsonTypeInfo<NetworkPerformanceRequest> Create_NetworkPerformanceRequest(JsonSerializerOptions options)
		{
			return null;
		}

		private static JsonPropertyInfo[] NetworkPerformanceRequestPropInit(JsonSerializerOptions options)
		{
			return null;
		}

		private void NetworkPerformanceRequestSerializeHandler(Utf8JsonWriter writer, [System.Runtime.CompilerServices.Nullable(2)] NetworkPerformanceRequest value)
		{
		}

		private static JsonParameterInfoValues[] NetworkPerformanceRequestCtorParamInit()
		{
			return null;
		}

		private JsonTypeInfo<SpawnFpsPerformanceRequest> Create_SpawnFpsPerformanceRequest(JsonSerializerOptions options)
		{
			return null;
		}

		private static JsonPropertyInfo[] SpawnFpsPerformanceRequestPropInit(JsonSerializerOptions options)
		{
			return null;
		}

		private void SpawnFpsPerformanceRequestSerializeHandler(Utf8JsonWriter writer, [System.Runtime.CompilerServices.Nullable(2)] SpawnFpsPerformanceRequest value)
		{
		}

		private static JsonParameterInfoValues[] SpawnFpsPerformanceRequestCtorParamInit()
		{
			return null;
		}

		private JsonTypeInfo<SpawnMemoryPerformanceRequest> Create_SpawnMemoryPerformanceRequest(JsonSerializerOptions options)
		{
			return null;
		}

		private static JsonPropertyInfo[] SpawnMemoryPerformanceRequestPropInit(JsonSerializerOptions options)
		{
			return null;
		}

		private void SpawnMemoryPerformanceRequestSerializeHandler(Utf8JsonWriter writer, [System.Runtime.CompilerServices.Nullable(2)] SpawnMemoryPerformanceRequest value)
		{
		}

		private static JsonParameterInfoValues[] SpawnMemoryPerformanceRequestCtorParamInit()
		{
			return null;
		}

		private JsonTypeInfo<StartGamePerformanceRequest> Create_StartGamePerformanceRequest(JsonSerializerOptions options)
		{
			return null;
		}

		private static JsonPropertyInfo[] StartGamePerformanceRequestPropInit(JsonSerializerOptions options)
		{
			return null;
		}

		private void StartGamePerformanceRequestSerializeHandler(Utf8JsonWriter writer, [System.Runtime.CompilerServices.Nullable(2)] StartGamePerformanceRequest value)
		{
		}

		private static JsonParameterInfoValues[] StartGamePerformanceRequestCtorParamInit()
		{
			return null;
		}

		private JsonTypeInfo<WwisePerformanceRequest> Create_WwisePerformanceRequest(JsonSerializerOptions options)
		{
			return null;
		}

		private static JsonPropertyInfo[] WwisePerformanceRequestPropInit(JsonSerializerOptions options)
		{
			return null;
		}

		private void WwisePerformanceRequestSerializeHandler(Utf8JsonWriter writer, [System.Runtime.CompilerServices.Nullable(2)] WwisePerformanceRequest value)
		{
		}

		private static JsonParameterInfoValues[] WwisePerformanceRequestCtorParamInit()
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

		public AnalyticsJsonContext()
			: base(null)
		{
		}

		public AnalyticsJsonContext(JsonSerializerOptions options)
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
