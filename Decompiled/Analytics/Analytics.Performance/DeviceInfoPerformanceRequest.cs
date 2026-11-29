using System.Text.Json.Serialization;
using System.Text.Json.Serialization.Metadata;

namespace Analytics.Performance;

public class DeviceInfoPerformanceRequest : AnalyticsRequest
{
	[JsonPropertyName("dpi")]
	public float Dpi => 0f;

	[JsonPropertyName("current_resolution_width")]
	public int CurrentResolutionWidth => 0;

	[JsonPropertyName("current_resolution_height")]
	public int CurrentResolutionHeight => 0;

	[JsonPropertyName("current_resolution_refresh_rate_ratio")]
	public double CurrentResolutionRefreshRateRatio => 0.0;

	[JsonPropertyName("compute_sub_group_size")]
	public int ComputeSubGroupSize => 0;

	[JsonPropertyName("constant_buffer_offset_alignment")]
	public int ConstantBufferOffsetAlignment => 0;

	[JsonPropertyName("device_model")]
	public string DeviceModel => null;

	[JsonPropertyName("device_unique_identifier")]
	public string DeviceUniqueIdentifier => null;

	[JsonPropertyName("graphics_device_id")]
	public int GraphicsDeviceID => 0;

	[JsonPropertyName("graphics_device_name")]
	public string GraphicsDeviceName => null;

	[JsonPropertyName("graphics_device_type")]
	public int GraphicsDeviceType => 0;

	[JsonPropertyName("graphics_device_vendor")]
	public string GraphicsDeviceVendor => null;

	[JsonPropertyName("graphics_device_vendor_id")]
	public int GraphicsDeviceVendorID => 0;

	[JsonPropertyName("graphics_device_version")]
	public string GraphicsDeviceVersion => null;

	[JsonPropertyName("graphics_memory_size")]
	public int GraphicsMemorySize => 0;

	[JsonPropertyName("graphics_shader_level")]
	public int GraphicsShaderLevel => 0;

	[JsonPropertyName("has_hidden_surface_removal_on_gpu")]
	public bool HasHiddenSurfaceRemovalOnGPU => false;

	[JsonPropertyName("max_compute_buffer_inputs_compute")]
	public int MaxComputeBufferInputsCompute => 0;

	[JsonPropertyName("max_compute_buffer_inputs_fragment")]
	public int MaxComputeBufferInputsFragment => 0;

	[JsonPropertyName("max_compute_buffer_inputs_vertex")]
	public int MaxComputeBufferInputsVertex => 0;

	[JsonPropertyName("max_graphics_buffer_size")]
	public long MaxGraphicsBufferSize => 0L;

	[JsonPropertyName("operating_system")]
	public string OperatingSystem => null;

	[JsonPropertyName("processor_count")]
	public int ProcessorCount => 0;

	[JsonPropertyName("processor_frequency")]
	public int ProcessorFrequency => 0;

	[JsonPropertyName("processor_type")]
	public string ProcessorType => null;

	[JsonPropertyName("rendering_threading_mode")]
	public int RenderingThreadingMode => 0;

	[JsonPropertyName("supported_random_write_target_count")]
	public int SupportedRandomWriteTargetCount => 0;

	[JsonPropertyName("supported_render_target_count")]
	public int SupportedRenderTargetCount => 0;

	[JsonPropertyName("supports_2d_array_textures")]
	public bool Supports2DArrayTextures => false;

	[JsonPropertyName("supports_async_compute")]
	public bool SupportsAsyncCompute => false;

	[JsonPropertyName("supports_async_gpu_readback")]
	public bool SupportsAsyncGPUReadback => false;

	[JsonPropertyName("supports_compute_shaders")]
	public bool SupportsComputeShaders => false;

	[JsonPropertyName("supports_cubemap_array_textures")]
	public bool SupportsCubemapArrayTextures => false;

	[JsonPropertyName("supports_indirect_arguments_buffer")]
	public bool SupportsIndirectArgumentsBuffer => false;

	[JsonPropertyName("supports_instancing")]
	public bool SupportsInstancing => false;

	[JsonPropertyName("supports_motion_vectors")]
	public bool SupportsMotionVectors => false;

	[JsonPropertyName("supports_set_constant_buffer")]
	public bool SupportsSetConstantBuffer => false;

	[JsonPropertyName("supports_store_and_resolve_action")]
	public bool SupportsStoreAndResolveAction => false;

	[JsonPropertyName("supports_tessellation_shaders")]
	public bool SupportsTessellationShaders => false;

	[JsonPropertyName("system_memory_size")]
	public int SystemMemorySize => 0;

	[JsonPropertyName("unsupported_identifier")]
	public string UnsupportedIdentifier => null;

	[JsonPropertyName("uses_load_store_actions")]
	public bool UsesLoadStoreActions => false;

	[JsonPropertyName("tpm_ek_status")]
	public string TpmEkStatus { get; }

	public DeviceInfoPerformanceRequest(string tpmEkStatus)
		: base(null)
	{
	}

	public override JsonTypeInfo GetJsonTypeInfo()
	{
		return null;
	}
}
