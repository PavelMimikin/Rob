namespace UnityEngine.Rendering;

public interface IDefaultVolumeProfileSettings : IRenderPipelineGraphicsSettings
{
	private bool UnityEngine_002ERendering_002EIRenderPipelineGraphicsSettings_002EisAvailableInPlayerBuild => UnityEngine_002ERendering_002EIRenderPipelineGraphicsSettings_002Eget_isAvailableInPlayerBuild();

	VolumeProfile volumeProfile { get; set; }

	private bool UnityEngine_002ERendering_002EIRenderPipelineGraphicsSettings_002Eget_isAvailableInPlayerBuild()
	{
		return false;
	}
}
