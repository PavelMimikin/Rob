using System.Runtime.CompilerServices;
using Core;
using UnityEngine;

namespace Game.Global.Settings;

[CreateAssetMenu(fileName = "SettingsPreset", menuName = "ScriptableObjects/Settings/GraphicsPreset")]
public class GraphicsSettingsPreset : ScriptableObject
{
	[field: SerializeField]
	public AnisotropicFiltering AnisotropicFiltering
	{
		[CompilerGenerated]
		get
		{
			//IL_0001: Unknown result type (might be due to invalid IL or missing references)
			return field;
		}
		[CompilerGenerated]
		private set
		{
			//IL_0001: Unknown result type (might be due to invalid IL or missing references)
			//IL_0002: Unknown result type (might be due to invalid IL or missing references)
			field = value;
		}
	}

	[field: SerializeField]
	public IdentifiedProperty<AntialiasingDescription> Antialiasing { get; private set; }

	[field: SerializeField]
	[field: Range(0.4f, 2f)]
	public float RenderScale { get; private set; }

	[field: SerializeField]
	public IdentifiedProperty<ShadowQualityPresetDescription> ShadowQualityPreset { get; private set; }

	[field: SerializeField]
	public bool AdditionalLights { get; private set; }

	[field: SerializeField]
	public bool AdditionalShadows { get; private set; }

	[field: SerializeField]
	public bool Postprocessing { get; private set; }

	[field: SerializeField]
	public FrameRateSetting FrameRate { get; private set; }

	[field: SerializeField]
	public bool VSync { get; private set; }

	[field: SerializeField]
	public bool DepthOfField { get; private set; }

	[field: SerializeField]
	[field: Range(0.4f, 2f)]
	public float LODBias { get; private set; }

	[field: SerializeField]
	public bool LODCrossFade { get; private set; }

	[field: SerializeField]
	public bool HDR { get; private set; }

	[field: SerializeField]
	public bool HBAO { get; private set; }

	[field: SerializeField]
	public IdentifiedProperty<GrassQualityPresetDescription> GrassQualityPreset { get; private set; }

	[field: SerializeField]
	public IdentifiedProperty<GrassVisibleDistanceDescription> GrassVisibleDistanceFactorPreset { get; private set; }

	[field: SerializeField]
	public IdentifiedProperty<WaterQualityPresetDescription> WaterQualityPresetDescription { get; private set; }

	[field: SerializeField]
	public bool ScreenSpaceReflections { get; private set; }

	[field: SerializeField]
	public bool AutoExposure { get; private set; }

	[field: SerializeField]
	public bool MotionBlur { get; private set; }

	[field: SerializeField]
	public bool UIBlur { get; private set; }

	[field: SerializeField]
	public IdentifiedProperty<RenderersCullingPresetDescription> RenderersCullingPreset { get; private set; }

	[field: SerializeField]
	public int StreamingMipmapsMemoryBudget { get; private set; }

	[field: SerializeField]
	public GlobalTextureMipmapLimitSetting GlobalTextureMipmapLimit { get; private set; }
}
