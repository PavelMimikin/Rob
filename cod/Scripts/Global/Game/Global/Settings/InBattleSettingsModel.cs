using UnityEngine.Rendering.Universal;
using Utils.Builder.Content.Water.Scripts.Data;
using Utils.Grass.Scripts.Data;
using Utils.RenderersCullingSystem;

namespace Game.Global.Settings
{
	public class InBattleSettingsModel
	{
		public bool IsPostProcessingEnabled { get; set; }

		public bool AdditionalLightsEnabled { get; set; }

		public bool DepthOfField { get; set; }

		public bool HBAO { get; set; }

		public bool MotionBlur { get; set; }

		public bool CrossFade { get; set; }

		public TextureQuality TextureQuality { get; set; }

		public TextureQuality MaxTextureQuality { get; set; }

		public MsaaQuality MsaaQuality { get; private set; }

		public AntialiasingMode Antialiasing { get; private set; }

		public GrassQualityPreset GrassQualityPreset { get; set; }

		public float GrassVisibleDistanceFactor { get; set; }

		public WaterQualityPreset WaterQualityPreset { get; set; }

		public RenderersCullingCommonSettings RenderersCullingCommonSettings { get; set; }

		public RenderersCullingPreset OrdinaryObjectsCullingPreset { get; set; }

		public RenderersCullingPreset HidingObjectCullingPreset { get; set; }

		public bool IsShadowsEnabled { get; set; }

		public float ShadowsDistance { get; set; }

		public bool UIBlurEnabled { get; set; }

		public bool IsUseAutoRepeatEnabled { get; set; }

		public bool SettingsUpdated { get; set; }

		public bool CloseInfoDialogOnCameraMove { get; set; }

		public bool VehicleAimPointEnabled { get; set; }

		public bool AimPointKickEnabled { get; set; }

		public void SetAntiAliasingMode(AntialiasingDescription antiAliasingMode, UniversalRenderPipelineAsset asset)
		{
		}
	}
}
