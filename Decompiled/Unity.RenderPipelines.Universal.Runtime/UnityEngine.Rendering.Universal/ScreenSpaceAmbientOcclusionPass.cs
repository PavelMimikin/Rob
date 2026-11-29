using UnityEngine.Rendering.RenderGraphModule;

namespace UnityEngine.Rendering.Universal;

public class ScreenSpaceAmbientOcclusionPass : ScriptableRenderPass
{
	private enum BlurTypes
	{
		Bilateral,
		Gaussian,
		Kawase
	}

	private enum ShaderPasses
	{
		AmbientOcclusion,
		BilateralBlurHorizontal,
		BilateralBlurVertical,
		BilateralBlurFinal,
		BilateralAfterOpaque,
		GaussianBlurHorizontal,
		GaussianBlurVertical,
		GaussianAfterOpaque,
		KawaseBlur,
		KawaseAfterOpaque
	}

	private struct SSAOMaterialParams
	{
		internal bool orthographicCamera = false;

		internal bool aoBlueNoise = false;

		internal bool aoInterleavedGradient = false;

		internal bool sampleCountHigh = false;

		internal bool sampleCountMedium = false;

		internal bool sampleCountLow = false;

		internal bool sourceDepthNormals = false;

		internal bool sourceDepthHigh = false;

		internal bool sourceDepthMedium = false;

		internal bool sourceDepthLow = false;

		internal Vector4 ssaoParams = default;

		internal SSAOMaterialParams(ref ScreenSpaceAmbientOcclusionSettings settings, bool isOrthographic)
		{
			//IL_0049: Unknown result type (might be due to invalid IL or missing references)
			//IL_004f: Unknown result type (might be due to invalid IL or missing references)
			//IL_0050: Unknown result type (might be due to invalid IL or missing references)
		}

		internal bool Equals(ref SSAOMaterialParams other)
		{
			return false;
		}
	}

	private class SSAOPassData
	{
		internal bool afterOpaque;

		internal ScreenSpaceAmbientOcclusionSettings.BlurQualityOptions BlurQuality;

		internal Material material;

		internal float directLightingStrength;

		internal TextureHandle cameraColor;

		internal TextureHandle AOTexture;

		internal TextureHandle finalTexture;

		internal TextureHandle blurTexture;

		internal TextureHandle cameraNormalsTexture;

		internal UniversalCameraData cameraData;
	}

	private readonly bool m_SupportsR8RenderTextureFormat;

	private int m_BlueNoiseTextureIndex;

	private Material m_Material;

	private Texture2D[] m_BlueNoiseTextures;

	private Vector4[] m_CameraTopLeftCorner;

	private Vector4[] m_CameraXExtent;

	private Vector4[] m_CameraYExtent;

	private Vector4[] m_CameraZExtent;

	private BlurTypes m_BlurType;

	private Matrix4x4[] m_CameraViewProjections;

	private ProfilingSampler m_ProfilingSampler;

	private RenderTextureDescriptor m_AOPassDescriptor;

	private ScreenSpaceAmbientOcclusionSettings m_CurrentSettings;

	private const string k_SSAOTextureName = "_ScreenSpaceOcclusionTexture";

	private const string k_AmbientOcclusionParamName = "_AmbientOcclusionParam";

	internal static readonly int s_AmbientOcclusionParamID;

	private static readonly int s_SSAOParamsID;

	private static readonly int s_SSAOBlueNoiseParamsID;

	private static readonly int s_BlueNoiseTextureID;

	private static readonly int s_SSAOFinalTextureID;

	private static readonly int s_CameraViewXExtentID;

	private static readonly int s_CameraViewYExtentID;

	private static readonly int s_CameraViewZExtentID;

	private static readonly int s_ProjectionParams2ID;

	private static readonly int s_CameraViewProjectionsID;

	private static readonly int s_CameraViewTopLeftCornerID;

	private static readonly int s_CameraNormalsTextureID;

	private SSAOMaterialParams m_SSAOParamsPrev;

	internal ScreenSpaceAmbientOcclusionPass()
	{
	}

	internal bool Setup(ref ScreenSpaceAmbientOcclusionSettings featureSettings, ref ScriptableRenderer renderer, ref Material material, ref Texture2D[] blueNoiseTextures)
	{
		return false;
	}

	private void SetupKeywordsAndParameters(ref ScreenSpaceAmbientOcclusionSettings settings, ref UniversalCameraData cameraData)
	{
	}

	private void InitSSAOPassData(ref SSAOPassData data)
	{
	}

	private static Vector4 ComputeScaleBias(in UnsafeGraphContext context, in TextureHandle source, in TextureHandle destination)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		return default;
	}

	public override void RecordRenderGraph(RenderGraph renderGraph, ContextContainer frameData)
	{
	}

	private void CreateRenderTextureHandles(RenderGraph renderGraph, UniversalResourceData resourceData, UniversalCameraData cameraData, out TextureHandle aoTexture, out TextureHandle blurTexture, out TextureHandle finalTexture)
	{
		aoTexture = default;
		blurTexture = default;
		finalTexture = default;
	}

	public override void OnCameraCleanup(CommandBuffer cmd)
	{
	}

	public void Dispose()
	{
	}
}
