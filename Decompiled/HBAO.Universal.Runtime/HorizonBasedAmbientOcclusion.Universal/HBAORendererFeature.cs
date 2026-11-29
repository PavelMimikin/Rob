using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using UnityEngine;
using UnityEngine.Experimental.Rendering;
using UnityEngine.Rendering;
using UnityEngine.Rendering.RenderGraphModule;
using UnityEngine.Rendering.Universal;
using UnityEngine.XR;

namespace HorizonBasedAmbientOcclusion.Universal;

public class HBAORendererFeature : ScriptableRendererFeature
{
	private class HBAORenderPass : ScriptableRenderPass
	{
		private class PassData
		{
			public Material Material { get; set; }

			public RenderTextureDescriptor TargetDescriptor
			{
				[CompilerGenerated]
				get
				{
					//IL_0001: Unknown result type (might be due to invalid IL or missing references)
					return field;
				}
				[CompilerGenerated]
				set
				{
					//IL_0001: Unknown result type (might be due to invalid IL or missing references)
					//IL_0002: Unknown result type (might be due to invalid IL or missing references)
					field = value;
				}
			}

			public RenderTextureDescriptor AOTextureDescriptor
			{
				[CompilerGenerated]
				get
				{
					//IL_0001: Unknown result type (might be due to invalid IL or missing references)
					return field;
				}
				[CompilerGenerated]
				set
				{
					//IL_0001: Unknown result type (might be due to invalid IL or missing references)
					//IL_0002: Unknown result type (might be due to invalid IL or missing references)
					field = value;
				}
			}

			public TextureHandle CameraDepthTexture { get; set; }

			public TextureHandle SourceTexture { get; set; }

			public TextureHandle AOTexture { get; set; }

			public TextureHandle TempTexture { get; set; }

			public TextureHandle DestinationTexture { get; set; }

			public CameraHistoryBuffers HistoryBuffers { get; set; }

			public RenderTargetIdentifier[] TemporalFilterRenderTargets { get; set; }

			public Mesh FullscreenTriangle { get; set; }

			public MaterialPropertyBlock MaterialProperties { get; set; }

			public bool UseLitAO { get; set; }

			public bool UseColorBleeding { get; set; }

			public bool UseBlur { get; set; }

			public bool UseTemporalFilter { get; set; }

			public float DirectLightingStrength { get; set; }

			public bool ShowDebug { get; set; }

			public bool ShowViewNormals { get; set; }

			public bool RenderingInSceneView { get; set; }
		}

		private static class Pass
		{
			public const int AO = 0;

			public const int AO_Deinterleaved = 1;

			public const int Deinterleave_Depth = 2;

			public const int Deinterleave_Normals = 3;

			public const int Atlas_AO_Deinterleaved = 4;

			public const int Reinterleave_AO = 5;

			public const int Blur = 6;

			public const int Temporal_Filter = 7;

			public const int Copy = 8;

			public const int Composite = 9;

			public const int Debug_ViewNormals = 10;
		}

		private static class ShaderProperties
		{
			public static int mainTex;

			public static int inputTex;

			public static int hbaoTex;

			public static int tempTex;

			public static int tempTex2;

			public static int noiseTex;

			public static int depthTex;

			public static int normalsTex;

			public static int ssaoTex;

			public static int[] depthSliceTex;

			public static int[] normalsSliceTex;

			public static int[] aoSliceTex;

			public static int[] deinterleaveOffset;

			public static int atlasOffset;

			public static int jitter;

			public static int uvTransform;

			public static int inputTexelSize;

			public static int aoTexelSize;

			public static int deinterleavedAOTexelSize;

			public static int reinterleavedAOTexelSize;

			public static int uvToView;

			public static int targetScale;

			public static int radius;

			public static int maxRadiusPixels;

			public static int negInvRadius2;

			public static int angleBias;

			public static int aoMultiplier;

			public static int intensity;

			public static int multiBounceInfluence;

			public static int offscreenSamplesContrib;

			public static int maxDistance;

			public static int distanceFalloff;

			public static int baseColor;

			public static int colorBleedSaturation;

			public static int albedoMultiplier;

			public static int colorBleedBrightnessMask;

			public static int colorBleedBrightnessMaskRange;

			public static int blurDeltaUV;

			public static int blurSharpness;

			public static int temporalParams;

			public static int historyBufferRTHandleScale;

			public static int cameraDepthTexture;

			public static int screenSpaceOcclusionTexture;

			public static int screenSpaceOcclusionParam;

			public static GlobalKeyword screenSpaceOcclusionKeyword;

			static ShaderProperties()
			{
			}

			public static string GetOrthographicProjectionKeyword(bool orthographic)
			{
				return null;
			}

			public static string GetQualityKeyword(HBAO.Quality quality)
			{
				return null;
			}

			public static string GetNoiseKeyword(HBAO.NoiseType noiseType)
			{
				return null;
			}

			public static string GetDeinterleavingKeyword(HBAO.Deinterleaving deinterleaving)
			{
				return null;
			}

			public static string GetDebugKeyword(HBAO.DebugMode debugMode)
			{
				return null;
			}

			public static string GetMultibounceKeyword(bool useMultiBounce, bool litAoModeEnabled)
			{
				return null;
			}

			public static string GetOffscreenSamplesContributionKeyword(float offscreenSamplesContribution)
			{
				return null;
			}

			public static string GetPerPixelNormalsKeyword(HBAO.PerPixelNormals perPixelNormals)
			{
				return null;
			}

			public static string GetBlurRadiusKeyword(HBAO.BlurType blurType)
			{
				return null;
			}

			public static string GetVarianceClippingKeyword(HBAO.VarianceClipping varianceClipping)
			{
				return null;
			}

			public static string GetColorBleedingKeyword(bool colorBleedingEnabled, bool litAoModeEnabled)
			{
				return null;
			}

			public static string GetModeKeyword(HBAO.Mode mode)
			{
				return null;
			}
		}

		private static class MersenneTwister
		{
			public static float[] Numbers;
		}

		private class CameraHistoryBuffers
		{
			public Camera camera { get; set; }

			public BufferedRTHandleSystem historyRTSystem { get; set; }

			public int frameCount { get; set; }

			public int lastRenderedFrame { get; set; }
		}

		private enum HistoryBufferType
		{
			AmbientOcclusion,
			ColorBleeding
		}

		public HBAO hbao;

		private static readonly Vector2[] s_jitter;

		private static readonly float[] s_temporalRotations;

		private static readonly float[] s_temporalOffsets;

		private Mesh m_FullscreenTriangle;

		private MaterialPropertyBlock m_MaterialPropertyBlock;

		private HBAO.Resolution? m_PreviousResolution;

		private HBAO.NoiseType? m_PreviousNoiseType;

		private bool m_PreviousColorBleedingEnabled;

		private StereoRenderingMode m_PrevStereoRenderingMode;

		private string[] m_ShaderKeywords;

		private RenderTargetIdentifier[] m_RtsDepth;

		private RenderTargetIdentifier[] m_RtsNormals;

		private RenderTargetIdentifier[] m_RtsTemporalFilter;

		private List<CameraHistoryBuffers> m_CameraHistoryBuffers;

		private Vector4[] m_UVToViewPerEye;

		private float[] m_RadiusPerEye;

		private ProfilingSampler m_ProfilingSampler;

		private Material material { get; set; }

		private RenderTargetIdentifier source
		{
			[CompilerGenerated]
			get
			{
				//IL_0001: Unknown result type (might be due to invalid IL or missing references)
				return field;
			}
			[CompilerGenerated]
			set
			{
				//IL_0001: Unknown result type (might be due to invalid IL or missing references)
				//IL_0002: Unknown result type (might be due to invalid IL or missing references)
				field = value;
			}
		}

		private CameraData cameraData { get; set; }

		private RenderTextureDescriptor sourceDesc
		{
			[CompilerGenerated]
			get
			{
				//IL_0001: Unknown result type (might be due to invalid IL or missing references)
				return field;
			}
			[CompilerGenerated]
			set
			{
				//IL_0001: Unknown result type (might be due to invalid IL or missing references)
				//IL_0002: Unknown result type (might be due to invalid IL or missing references)
				field = value;
			}
		}

		private RenderTextureDescriptor aoDesc
		{
			[CompilerGenerated]
			get
			{
				//IL_0001: Unknown result type (might be due to invalid IL or missing references)
				return field;
			}
			[CompilerGenerated]
			set
			{
				//IL_0001: Unknown result type (might be due to invalid IL or missing references)
				//IL_0002: Unknown result type (might be due to invalid IL or missing references)
				field = value;
			}
		}

		private RenderTextureDescriptor deinterleavedDepthDesc
		{
			[CompilerGenerated]
			get
			{
				//IL_0001: Unknown result type (might be due to invalid IL or missing references)
				return field;
			}
			[CompilerGenerated]
			set
			{
				//IL_0001: Unknown result type (might be due to invalid IL or missing references)
				//IL_0002: Unknown result type (might be due to invalid IL or missing references)
				field = value;
			}
		}

		private RenderTextureDescriptor deinterleavedNormalsDesc
		{
			[CompilerGenerated]
			get
			{
				//IL_0001: Unknown result type (might be due to invalid IL or missing references)
				return field;
			}
			[CompilerGenerated]
			set
			{
				//IL_0001: Unknown result type (might be due to invalid IL or missing references)
				//IL_0002: Unknown result type (might be due to invalid IL or missing references)
				field = value;
			}
		}

		private RenderTextureDescriptor deinterleavedAoDesc
		{
			[CompilerGenerated]
			get
			{
				//IL_0001: Unknown result type (might be due to invalid IL or missing references)
				return field;
			}
			[CompilerGenerated]
			set
			{
				//IL_0001: Unknown result type (might be due to invalid IL or missing references)
				//IL_0002: Unknown result type (might be due to invalid IL or missing references)
				field = value;
			}
		}

		private RenderTextureDescriptor reinterleavedAoDesc
		{
			[CompilerGenerated]
			get
			{
				//IL_0001: Unknown result type (might be due to invalid IL or missing references)
				return field;
			}
			[CompilerGenerated]
			set
			{
				//IL_0001: Unknown result type (might be due to invalid IL or missing references)
				//IL_0002: Unknown result type (might be due to invalid IL or missing references)
				field = value;
			}
		}

		private RenderTextureDescriptor ssaoDesc
		{
			[CompilerGenerated]
			get
			{
				//IL_0001: Unknown result type (might be due to invalid IL or missing references)
				return field;
			}
			[CompilerGenerated]
			set
			{
				//IL_0001: Unknown result type (might be due to invalid IL or missing references)
				//IL_0002: Unknown result type (might be due to invalid IL or missing references)
				field = value;
			}
		}

		private RenderTextureFormat colorFormat
		{
			[CompilerGenerated]
			get
			{
				//IL_0001: Unknown result type (might be due to invalid IL or missing references)
				return field;
			}
			[CompilerGenerated]
			set
			{
				//IL_0001: Unknown result type (might be due to invalid IL or missing references)
				//IL_0002: Unknown result type (might be due to invalid IL or missing references)
				field = value;
			}
		}

		private RenderTextureFormat ssaoFormat
		{
			[CompilerGenerated]
			get
			{
				//IL_0001: Unknown result type (might be due to invalid IL or missing references)
				return field;
			}
			[CompilerGenerated]
			set
			{
				//IL_0001: Unknown result type (might be due to invalid IL or missing references)
				//IL_0002: Unknown result type (might be due to invalid IL or missing references)
				field = value;
			}
		}

		private GraphicsFormat graphicsColorFormat
		{
			[CompilerGenerated]
			get
			{
				//IL_0001: Unknown result type (might be due to invalid IL or missing references)
				return field;
			}
			[CompilerGenerated]
			set
			{
				//IL_0001: Unknown result type (might be due to invalid IL or missing references)
				//IL_0002: Unknown result type (might be due to invalid IL or missing references)
				field = value;
			}
		}

		private GraphicsFormat graphicsDepthFormat
		{
			[CompilerGenerated]
			get
			{
				//IL_0001: Unknown result type (might be due to invalid IL or missing references)
				return field;
			}
			[CompilerGenerated]
			set
			{
				//IL_0001: Unknown result type (might be due to invalid IL or missing references)
				//IL_0002: Unknown result type (might be due to invalid IL or missing references)
				field = value;
			}
		}

		private GraphicsFormat graphicsNormalsFormat
		{
			[CompilerGenerated]
			get
			{
				//IL_0001: Unknown result type (might be due to invalid IL or missing references)
				return field;
			}
			[CompilerGenerated]
			set
			{
				//IL_0001: Unknown result type (might be due to invalid IL or missing references)
				//IL_0002: Unknown result type (might be due to invalid IL or missing references)
				field = value;
			}
		}

		private RenderTextureFormat depthFormat
		{
			[CompilerGenerated]
			get
			{
				//IL_0001: Unknown result type (might be due to invalid IL or missing references)
				return field;
			}
			[CompilerGenerated]
			set
			{
				//IL_0001: Unknown result type (might be due to invalid IL or missing references)
				//IL_0002: Unknown result type (might be due to invalid IL or missing references)
				field = value;
			}
		}

		private RenderTextureFormat normalsFormat
		{
			[CompilerGenerated]
			get
			{
				//IL_0001: Unknown result type (might be due to invalid IL or missing references)
				return field;
			}
			[CompilerGenerated]
			set
			{
				//IL_0001: Unknown result type (might be due to invalid IL or missing references)
				//IL_0002: Unknown result type (might be due to invalid IL or missing references)
				field = value;
			}
		}

		private bool motionVectorsSupported { get; set; }

		private Texture2D noiseTex { get; set; }

		private static bool isLinearColorSpace => false;

		private bool renderingInSceneView => false;

		private Mesh fullscreenTriangle => null;

		private MaterialPropertyBlock materialPropertyBlock => null;

		public void FillSupportedRenderTextureFormats()
		{
		}

		public void Setup(Shader shader, ScriptableRenderer renderer, RenderingData renderingData)
		{
		}

		[Obsolete]
		public override void OnCameraSetup(CommandBuffer cmd, ref RenderingData renderingData)
		{
		}

		[Obsolete]
		public override void Configure(CommandBuffer cmd, RenderTextureDescriptor cameraTextureDescriptor)
		{
		}

		[Obsolete]
		public override void Execute(ScriptableRenderContext context, ref RenderingData renderingData)
		{
		}

		public override void RecordRenderGraph(RenderGraph renderGraph, ContextContainer frameData)
		{
		}

		private static void ExecutePass(PassData data, UnsafeGraphContext rgContext)
		{
		}

		public override void FrameCleanup(CommandBuffer cmd)
		{
		}

		public void Cleanup()
		{
		}

		private void FetchVolumeComponent()
		{
		}

		private void FetchRenderParameters(RenderTextureDescriptor cameraTextureDesc)
		{
		}

		private RTHandle HistoryBufferAllocator(RTHandleSystem rtHandleSystem, int frameIndex)
		{
			return null;
		}

		private void AllocCameraHistoryBuffers(ref CameraHistoryBuffers buffers)
		{
		}

		private void AllocCameraHistoryBuffersRG(UniversalCameraData cameraData, ref CameraHistoryBuffers buffers)
		{
		}

		private void ReleaseCameraHistoryBuffers(ref CameraHistoryBuffers buffers)
		{
		}

		private CameraHistoryBuffers GetCurrentCameraHistoryBuffers()
		{
			return null;
		}

		private CameraHistoryBuffers GetCurrentCameraHistoryBuffersRG(UniversalCameraData cameraData)
		{
			return null;
		}

		private void CopySource(CommandBuffer cmd)
		{
		}

		private void AO(CommandBuffer cmd)
		{
		}

		private void DeinterleavedAO(CommandBuffer cmd)
		{
		}

		private void Blur(CommandBuffer cmd)
		{
		}

		private void TemporalFilter(CommandBuffer cmd, CameraHistoryBuffers buffers)
		{
		}

		private void Composite(CommandBuffer cmd)
		{
		}

		private void UpdateMaterialProperties()
		{
		}

		private void UpdateMaterialPropertiesRG(UniversalCameraData cameraData)
		{
		}

		private void UpdateShaderKeywords()
		{
		}

		private void UpdateShaderKeywordsRG(UniversalCameraData cameraData)
		{
		}

		private void CheckParameters()
		{
		}

		private RenderTextureDescriptor GetStereoCompatibleDescriptor(int width, int height, RenderTextureFormat format = (RenderTextureFormat)7, int depthBufferBits = 0, RenderTextureReadWrite readWrite = (RenderTextureReadWrite)0)
		{
			//IL_0002: Unknown result type (might be due to invalid IL or missing references)
			//IL_0008: Unknown result type (might be due to invalid IL or missing references)
			return default;
		}

		private static void BlitFullscreenTriangle(CommandBuffer cmd, RenderTargetIdentifier source, RenderTargetIdentifier destination, Material material, Mesh fullscreenTriangle, int passIndex = 0)
		{
		}

		private static void BlitFullscreenTriangle(CommandBuffer cmd, RenderTexture source, RenderTargetIdentifier destination, Material material, Mesh fullscreenTriangle, int passIndex, MaterialPropertyBlock properties)
		{
		}

		private static void BlitFullscreenTriangle(CommandBuffer cmd, RenderTargetIdentifier source, RenderTargetIdentifier destination, Rect viewportRect, Material material, Mesh fullscreenTriangle, int passIndex = 0)
		{
		}

		private static void BlitFullscreenTriangle(CommandBuffer cmd, RenderTexture source, RenderTargetIdentifier destination, Rect viewportRect, Material material, Mesh fullscreenTriangle, int passIndex, MaterialPropertyBlock properties)
		{
		}

		private static void BlitFullscreenTriangle(CommandBuffer cmd, RenderTargetIdentifier source, RenderTargetIdentifier[] destinations, Material material, Mesh fullscreenTriangle, int passIndex = 0)
		{
		}

		private static void BlitFullscreenTriangle(CommandBuffer cmd, RenderTexture source, RenderTargetIdentifier[] destinations, Material material, Mesh fullscreenTriangle, int passIndex, MaterialPropertyBlock properties)
		{
		}

		private static void BlitFullscreenTriangle(CommandBuffer cmd, RenderTargetIdentifier source, RenderTargetIdentifier[] destinations, Rect viewportRect, Material material, Mesh fullscreenTriangle, int passIndex = 0)
		{
		}

		private static void BlitFullscreenTriangle(CommandBuffer cmd, RenderTexture source, RenderTargetIdentifier[] destinations, Rect viewportRect, Material material, Mesh fullscreenTriangle, int passIndex, MaterialPropertyBlock properties)
		{
		}

		private static void BlitFullscreenTriangleWithClear(CommandBuffer cmd, RenderTargetIdentifier source, RenderTargetIdentifier destination, Material material, Color clearColor, Mesh fullscreenTriangle, int passIndex = 0)
		{
		}

		private static void BlitFullscreenTriangleWithClear(CommandBuffer cmd, RenderTexture source, RenderTargetIdentifier destination, Material material, Color clearColor, Mesh fullscreenTriangle, int passIndex, MaterialPropertyBlock properties)
		{
		}

		private Vector2 AdjustBrightnessMaskToGammaSpace(Vector2 v)
		{
			//IL_0002: Unknown result type (might be due to invalid IL or missing references)
			//IL_0008: Unknown result type (might be due to invalid IL or missing references)
			return default;
		}

		private float ToGammaSpace(float v)
		{
			return 0f;
		}

		private Vector2 ToGammaSpace(Vector2 v)
		{
			//IL_0002: Unknown result type (might be due to invalid IL or missing references)
			//IL_0008: Unknown result type (might be due to invalid IL or missing references)
			return default;
		}

		private void CreateNoiseTexture()
		{
		}
	}

	[SerializeField]
	[HideInInspector]
	private Shader shader;

	private HBAORenderPass m_HBAORenderPass;

	private void OnDisable()
	{
	}

	public override void Create()
	{
	}

	protected override void Dispose(bool disposing)
	{
	}

	public override void AddRenderPasses(ScriptableRenderer renderer, ref RenderingData renderingData)
	{
	}
}
