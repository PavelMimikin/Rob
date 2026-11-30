using UnityEngine;

namespace UI
{
	public class QualitySettingsView : MonoBehaviour
	{
		[field: SerializeField]
		public StepperView AntiAliasingMode { get; private set; }

		[field: SerializeField]
		public SliderView RenderScale { get; private set; }

		[field: SerializeField]
		public StepperView ShadowsQuality { get; private set; }

		[field: SerializeField]
		public ToggleStateView AdditionalLights { get; private set; }

		[field: SerializeField]
		public ToggleStateView AdditionalCastShadows { get; private set; }

		[field: SerializeField]
		public ToggleStateView PostProcessing { get; private set; }

		[field: SerializeField]
		public ToggleStateView VSync { get; private set; }

		[field: SerializeField]
		public StepperView FrameRate { get; private set; }

		[field: SerializeField]
		public ToggleStateView DepthOfField { get; private set; }

		[field: SerializeField]
		public SliderView LODBias { get; private set; }

		[field: SerializeField]
		public ToggleStateView LODCrossFade { get; private set; }

		[field: SerializeField]
		public ToggleStateView HDR { get; private set; }

		[field: SerializeField]
		public ToggleStateView HBAO { get; private set; }

		[field: SerializeField]
		public StepperView GrassQuality { get; private set; }

		[field: SerializeField]
		public StepperView GrassVisibleDistanceFactor { get; private set; }

		[field: SerializeField]
		public StepperView WaterQuality { get; private set; }

		[field: SerializeField]
		public ToggleStateView ScreenSpaceReflections { get; private set; }

		[field: SerializeField]
		public ToggleStateView AutoExposure { get; private set; }

		[field: SerializeField]
		public ToggleStateView MotionBlur { get; private set; }

		[field: SerializeField]
		public ToggleStateView UIBlur { get; private set; }

		[field: SerializeField]
		public StepperView RenderersCullingPreset { get; private set; }

		[field: SerializeField]
		public ToggleStateView FullScreen { get; private set; }

		[field: SerializeField]
		public StepperView Resolution { get; private set; }

		[field: SerializeField]
		public StepperView GraphicQuality { get; private set; }

		[field: SerializeField]
		public StepperView GlobalTextureMipmapLimit { get; private set; }
	}
}
