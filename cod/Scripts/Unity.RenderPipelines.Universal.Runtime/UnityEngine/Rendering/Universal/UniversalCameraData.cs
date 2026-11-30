using System;
using System.Collections.Generic;
using UnityEngine.Experimental.Rendering;

namespace UnityEngine.Rendering.Universal
{
	public class UniversalCameraData : ContextItem
	{
		private Matrix4x4 m_ViewMatrix;

		private Matrix4x4 m_ProjectionMatrix;

		private Matrix4x4 m_JitterMatrix;

		private bool m_CachedRenderIntoTextureXR;

		private bool m_InitBuiltinXRConstants;

		public Camera camera;

		public int scaledWidth;

		public int scaledHeight;

		internal UniversalCameraHistory m_HistoryManager;

		public CameraRenderType renderType;

		public RenderTexture targetTexture;

		public RenderTextureDescriptor cameraTargetDescriptor;

		internal Rect pixelRect;

		internal bool useScreenCoordOverride;

		internal Vector4 screenSizeOverride;

		internal Vector4 screenCoordScaleBias;

		internal int pixelWidth;

		internal int pixelHeight;

		internal float aspectRatio;

		public float renderScale;

		internal ImageScalingMode imageScalingMode;

		internal ImageUpscalingFilter upscalingFilter;

		internal bool fsrOverrideSharpness;

		internal float fsrSharpness;

		internal HDRColorBufferPrecision hdrColorBufferPrecision;

		public bool clearDepth;

		public CameraType cameraType;

		public bool isDefaultViewport;

		public bool isHdrEnabled;

		public bool allowHDROutput;

		public bool isAlphaOutputEnabled;

		public bool requiresDepthTexture;

		public bool requiresOpaqueTexture;

		public bool postProcessingRequiresDepthTexture;

		public bool xrRendering;

		internal bool useGPUOcclusionCulling;

		internal bool stackLastCameraOutputToHDR;

		internal bool rendersOffscreenUI;

		internal bool blitsOffscreenUICover;

		public SortingCriteria defaultOpaqueSortFlags;

		public float maxShadowDistance;

		public bool postProcessEnabled;

		internal bool stackAnyPostProcessingEnabled;

		public IEnumerator<Action<RenderTargetIdentifier, CommandBuffer>> captureActions;

		public LayerMask volumeLayerMask;

		public Transform volumeTrigger;

		public bool isStopNaNEnabled;

		public bool isDitheringEnabled;

		public AntialiasingMode antialiasing;

		public AntialiasingQuality antialiasingQuality;

		public ScriptableRenderer renderer;

		public bool resolveFinalTarget;

		public Vector3 worldSpaceCameraPos;

		public Color backgroundColor;

		internal TaaHistory taaHistory;

		internal StpHistory stpHistory;

		internal TemporalAA.Settings taaSettings;

		public Camera baseCamera;

		internal bool isLastBaseCamera;

		public UniversalCameraHistory historyManager
		{
			get
			{
				return null;
			}
			set
			{
			}
		}

		internal bool requireSrgbConversion
		{
			get
			{
				return false;
			}
		}

		public bool isGameCamera
		{
			get
			{
				return false;
			}
		}

		public bool isSceneViewCamera
		{
			get
			{
				return false;
			}
		}

		public bool isPreviewCamera
		{
			get
			{
				return false;
			}
		}

		internal bool isRenderPassSupportedCamera
		{
			get
			{
				return false;
			}
		}

		internal bool resolveToScreen
		{
			get
			{
				return false;
			}
		}

		public bool isHDROutputActive
		{
			get
			{
				return false;
			}
		}

		public HDROutputUtils.HDRDisplayInformation hdrDisplayInformation
		{
			get
			{
				return default(HDROutputUtils.HDRDisplayInformation);
			}
		}

		public ColorGamut hdrDisplayColorGamut
		{
			get
			{
				return (ColorGamut)0;
			}
		}

		public bool rendersOverlayUI
		{
			get
			{
				return false;
			}
		}

		public XRPass xr { get; internal set; }

		internal XRPassUniversal xrUniversal
		{
			get
			{
				return null;
			}
		}

		internal bool resetHistory
		{
			get
			{
				return false;
			}
		}

		[Obsolete("This rendering path is for Compatibility Mode only which has been deprecated and hidden behind URP_COMPATIBILITY_MODE define. This will do nothing.")]
		public Matrix4x4 GetGPUProjectionMatrix(int viewIndex = 0)
		{
			//IL_0002: Unknown result type (might be due to invalid IL or missing references)
			//IL_0008: Unknown result type (might be due to invalid IL or missing references)
			return default(Matrix4x4);
		}

		[Obsolete("This rendering path is for Compatibility Mode only which has been deprecated and hidden behind URP_COMPATIBILITY_MODE define. This will do nothing.")]
		public Matrix4x4 GetGPUProjectionMatrixNoJitter(int viewIndex = 0)
		{
			//IL_0002: Unknown result type (might be due to invalid IL or missing references)
			//IL_0008: Unknown result type (might be due to invalid IL or missing references)
			return default(Matrix4x4);
		}

		[Obsolete("This rendering path is for Compatibility Mode only which has been deprecated and hidden behind URP_COMPATIBILITY_MODE define. This will do nothing.")]
		public bool IsCameraProjectionMatrixFlipped()
		{
			return false;
		}

		internal void SetViewAndProjectionMatrix(Matrix4x4 viewMatrix, Matrix4x4 projectionMatrix)
		{
		}

		internal void SetViewProjectionAndJitterMatrix(Matrix4x4 viewMatrix, Matrix4x4 projectionMatrix, Matrix4x4 jitterMatrix)
		{
		}

		internal void PushBuiltinShaderConstantsXR(RasterCommandBuffer cmd, bool renderIntoTexture)
		{
		}

		public Matrix4x4 GetViewMatrix(int viewIndex = 0)
		{
			//IL_0002: Unknown result type (might be due to invalid IL or missing references)
			//IL_0008: Unknown result type (might be due to invalid IL or missing references)
			return default(Matrix4x4);
		}

		public Matrix4x4 GetProjectionMatrix(int viewIndex = 0)
		{
			//IL_0002: Unknown result type (might be due to invalid IL or missing references)
			//IL_0008: Unknown result type (might be due to invalid IL or missing references)
			return default(Matrix4x4);
		}

		internal Matrix4x4 GetProjectionMatrixNoJitter(int viewIndex = 0)
		{
			//IL_0002: Unknown result type (might be due to invalid IL or missing references)
			//IL_0008: Unknown result type (might be due to invalid IL or missing references)
			return default(Matrix4x4);
		}

		internal Matrix4x4 GetGPUProjectionMatrix(bool renderIntoTexture, int viewIndex = 0)
		{
			//IL_0002: Unknown result type (might be due to invalid IL or missing references)
			//IL_0008: Unknown result type (might be due to invalid IL or missing references)
			return default(Matrix4x4);
		}

		public bool IsHandleYFlipped(RTHandle handle)
		{
			return false;
		}

		public bool IsRenderTargetProjectionMatrixFlipped(RTHandle color, RTHandle depth = null)
		{
			return false;
		}

		internal bool IsTemporalAARequested()
		{
			return false;
		}

		internal bool IsTemporalAAEnabled()
		{
			return false;
		}

		internal bool IsSTPRequested()
		{
			return false;
		}

		internal bool IsSTPEnabled()
		{
			return false;
		}

		public override void Reset()
		{
		}
	}
}
