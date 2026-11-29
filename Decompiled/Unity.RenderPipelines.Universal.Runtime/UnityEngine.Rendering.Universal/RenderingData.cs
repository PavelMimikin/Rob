namespace UnityEngine.Rendering.Universal;

public struct RenderingData
{
	internal ContextContainer frameData = null;

	public CameraData cameraData = default;

	public LightData lightData = default;

	public ShadowData shadowData = default;

	public PostProcessingData postProcessingData = default;

	internal UniversalRenderingData universalRenderingData => null;

	public ref CullingResults cullResults
	{
		get
		{
			throw null;
		}
	}

	public ref bool supportsDynamicBatching
	{
		get
		{
			throw null;
		}
	}

	public ref PerObjectData perObjectData
	{
		get
		{
			throw null;
		}
	}

	public ref bool postProcessingEnabled
	{
		get
		{
			throw null;
		}
	}

	internal RenderingData(ContextContainer frameData)
	{
	}
}
