using System.Text.Json.Serialization;
using System.Text.Json.Serialization.Metadata;

namespace Analytics.Performance
{
	public class GraphicsSettingsPerformanceRequest : AnalyticsRequest
	{
		[JsonPropertyName("render_scale")]
		public float RenderScale { get; set; }

		[JsonPropertyName("shadows_quality_preset_id")]
		public string ShadowsQualityPresetId { get; set; }

		[JsonPropertyName("additional_lights")]
		public bool AdditionalLights { get; set; }

		[JsonPropertyName("additional_shadows")]
		public bool AdditionalShadows { get; set; }

		[JsonPropertyName("postprocessing")]
		public bool Postprocessing { get; set; }

		[JsonPropertyName("vsync")]
		public bool VSync { get; set; }

		[JsonPropertyName("frame_rate")]
		public int FrameRate { get; set; }

		[JsonPropertyName("depth_of_field")]
		public bool DepthOfField { get; set; }

		[JsonPropertyName("lod_bias")]
		public float LODBias { get; set; }

		[JsonPropertyName("lod_cross_fade")]
		public bool LODCrossFade { get; set; }

		[JsonPropertyName("hdr")]
		public bool HDR { get; set; }

		[JsonPropertyName("hbao")]
		public bool HBAO { get; set; }

		[JsonPropertyName("grass_quality_preset")]
		public string GrassQualityPreset { get; set; }

		[JsonPropertyName("grass_visible_distance_factor_preset")]
		public string GrassVisibleDistanceFactorPreset { get; set; }

		[JsonPropertyName("water_quality_preset")]
		public string WaterQualityPreset { get; set; }

		[JsonPropertyName("screen_space_reflections")]
		public bool ScreenSpaceReflections { get; set; }

		[JsonPropertyName("auto_exposure")]
		public bool AutoExposure { get; set; }

		[JsonPropertyName("motion_blur")]
		public bool MotionBlur { get; set; }

		[JsonPropertyName("ui_blur")]
		public bool UIBlur { get; set; }

		[JsonPropertyName("full_screen")]
		public bool FullScreen { get; set; }

		[JsonPropertyName("resolution_width")]
		public int Width { get; set; }

		[JsonPropertyName("resolution_height")]
		public int Height { get; set; }

		[JsonPropertyName("setting_quality")]
		public string SettingQuality { get; set; }

		[JsonPropertyName("anisotropic_filtering")]
		public string AnisotropicFiltering { get; set; }

		[JsonPropertyName("streaming_mipmaps_memory_budget")]
		public int StreamingMipmapsMemoryBudget { get; set; }

		[JsonPropertyName("global_texture_mipmap_limit")]
		public string GlobalTextureMipmapLimit { get; set; }

		[JsonPropertyName("renderers_culling_preset")]
		public string RenderersCullingPreset { get; set; }

		[JsonPropertyName("anti_aliasing_mode")]
		public string AntiAliasingMode { get; set; }

		public GraphicsSettingsPerformanceRequest()
			: base(null)
		{
		}

		public override JsonTypeInfo GetJsonTypeInfo()
		{
			return null;
		}
	}
}
