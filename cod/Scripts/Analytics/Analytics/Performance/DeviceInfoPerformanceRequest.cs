using System.Runtime.CompilerServices;
using System.Text.Json.Serialization;
using System.Text.Json.Serialization.Metadata;

namespace Analytics.Performance
{
	public class DeviceInfoPerformanceRequest : AnalyticsRequest
	{
		[CompilerGenerated]
		private readonly string _003CTpmEkStatus_003Ek__BackingField;

		[JsonPropertyName("dpi")]
		public float Dpi
		{
			get
			{
				return 0f;
			}
		}

		[JsonPropertyName("current_resolution_width")]
		public int CurrentResolutionWidth
		{
			get
			{
				return 0;
			}
		}

		[JsonPropertyName("current_resolution_height")]
		public int CurrentResolutionHeight
		{
			get
			{
				return 0;
			}
		}

		[JsonPropertyName("current_resolution_refresh_rate_ratio")]
		public double CurrentResolutionRefreshRateRatio
		{
			get
			{
				return 0.0;
			}
		}

		[JsonPropertyName("compute_sub_group_size")]
		public int ComputeSubGroupSize
		{
			get
			{
				return 0;
			}
		}

		[JsonPropertyName("constant_buffer_offset_alignment")]
		public int ConstantBufferOffsetAlignment
		{
			get
			{
				return 0;
			}
		}

		[JsonPropertyName("device_model")]
		public string DeviceModel
		{
			get
			{
				return null;
			}
		}

		[JsonPropertyName("device_unique_identifier")]
		public string DeviceUniqueIdentifier
		{
			get
			{
				return null;
			}
		}

		[JsonPropertyName("graphics_device_id")]
		public int GraphicsDeviceID
		{
			get
			{
				return 0;
			}
		}

		[JsonPropertyName("graphics_device_name")]
		public string GraphicsDeviceName
		{
			get
			{
				return null;
			}
		}

		[JsonPropertyName("graphics_device_type")]
		public int GraphicsDeviceType
		{
			get
			{
				return 0;
			}
		}

		[JsonPropertyName("graphics_device_vendor")]
		public string GraphicsDeviceVendor
		{
			get
			{
				return null;
			}
		}

		[JsonPropertyName("graphics_device_vendor_id")]
		public int GraphicsDeviceVendorID
		{
			get
			{
				return 0;
			}
		}

		[JsonPropertyName("graphics_device_version")]
		public string GraphicsDeviceVersion
		{
			get
			{
				return null;
			}
		}

		[JsonPropertyName("graphics_memory_size")]
		public int GraphicsMemorySize
		{
			get
			{
				return 0;
			}
		}

		[JsonPropertyName("graphics_shader_level")]
		public int GraphicsShaderLevel
		{
			get
			{
				return 0;
			}
		}

		[JsonPropertyName("has_hidden_surface_removal_on_gpu")]
		public bool HasHiddenSurfaceRemovalOnGPU
		{
			get
			{
				return false;
			}
		}

		[JsonPropertyName("max_compute_buffer_inputs_compute")]
		public int MaxComputeBufferInputsCompute
		{
			get
			{
				return 0;
			}
		}

		[JsonPropertyName("max_compute_buffer_inputs_fragment")]
		public int MaxComputeBufferInputsFragment
		{
			get
			{
				return 0;
			}
		}

		[JsonPropertyName("max_compute_buffer_inputs_vertex")]
		public int MaxComputeBufferInputsVertex
		{
			get
			{
				return 0;
			}
		}

		[JsonPropertyName("max_graphics_buffer_size")]
		public long MaxGraphicsBufferSize
		{
			get
			{
				return 0L;
			}
		}

		[JsonPropertyName("operating_system")]
		public string OperatingSystem
		{
			get
			{
				return null;
			}
		}

		[JsonPropertyName("processor_count")]
		public int ProcessorCount
		{
			get
			{
				return 0;
			}
		}

		[JsonPropertyName("processor_frequency")]
		public int ProcessorFrequency
		{
			get
			{
				return 0;
			}
		}

		[JsonPropertyName("processor_type")]
		public string ProcessorType
		{
			get
			{
				return null;
			}
		}

		[JsonPropertyName("rendering_threading_mode")]
		public int RenderingThreadingMode
		{
			get
			{
				return 0;
			}
		}

		[JsonPropertyName("supported_random_write_target_count")]
		public int SupportedRandomWriteTargetCount
		{
			get
			{
				return 0;
			}
		}

		[JsonPropertyName("supported_render_target_count")]
		public int SupportedRenderTargetCount
		{
			get
			{
				return 0;
			}
		}

		[JsonPropertyName("supports_2d_array_textures")]
		public bool Supports2DArrayTextures
		{
			get
			{
				return false;
			}
		}

		[JsonPropertyName("supports_async_compute")]
		public bool SupportsAsyncCompute
		{
			get
			{
				return false;
			}
		}

		[JsonPropertyName("supports_async_gpu_readback")]
		public bool SupportsAsyncGPUReadback
		{
			get
			{
				return false;
			}
		}

		[JsonPropertyName("supports_compute_shaders")]
		public bool SupportsComputeShaders
		{
			get
			{
				return false;
			}
		}

		[JsonPropertyName("supports_cubemap_array_textures")]
		public bool SupportsCubemapArrayTextures
		{
			get
			{
				return false;
			}
		}

		[JsonPropertyName("supports_indirect_arguments_buffer")]
		public bool SupportsIndirectArgumentsBuffer
		{
			get
			{
				return false;
			}
		}

		[JsonPropertyName("supports_instancing")]
		public bool SupportsInstancing
		{
			get
			{
				return false;
			}
		}

		[JsonPropertyName("supports_motion_vectors")]
		public bool SupportsMotionVectors
		{
			get
			{
				return false;
			}
		}

		[JsonPropertyName("supports_set_constant_buffer")]
		public bool SupportsSetConstantBuffer
		{
			get
			{
				return false;
			}
		}

		[JsonPropertyName("supports_store_and_resolve_action")]
		public bool SupportsStoreAndResolveAction
		{
			get
			{
				return false;
			}
		}

		[JsonPropertyName("supports_tessellation_shaders")]
		public bool SupportsTessellationShaders
		{
			get
			{
				return false;
			}
		}

		[JsonPropertyName("system_memory_size")]
		public int SystemMemorySize
		{
			get
			{
				return 0;
			}
		}

		[JsonPropertyName("unsupported_identifier")]
		public string UnsupportedIdentifier
		{
			get
			{
				return null;
			}
		}

		[JsonPropertyName("uses_load_store_actions")]
		public bool UsesLoadStoreActions
		{
			get
			{
				return false;
			}
		}

		[JsonPropertyName("tpm_ek_status")]
		public string TpmEkStatus
		{
			[CompilerGenerated]
			get
			{
				return _003CTpmEkStatus_003Ek__BackingField;
			}
		}

		public DeviceInfoPerformanceRequest(string tpmEkStatus)
			: base(null)
		{
		}

		public override JsonTypeInfo GetJsonTypeInfo()
		{
			return null;
		}
	}
}
