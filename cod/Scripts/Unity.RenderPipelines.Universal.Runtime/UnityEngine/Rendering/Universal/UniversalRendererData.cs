using System;

namespace UnityEngine.Rendering.Universal
{
	[Serializable]
	[ReloadGroup]
	[ExcludeFromPreset]
	public class UniversalRendererData : ScriptableRendererData, ISerializationCallbackReceiver
	{
		[Obsolete("Moved to UniversalRenderPipelineRuntimeXRResources on GraphicsSettings. #from(2023.3)")]
		public XRSystemData xrSystemData;

		public PostProcessData postProcessData;

		private const int k_LatestAssetVersion = 3;

		[SerializeField]
		private int m_AssetVersion;

		[SerializeField]
		private LayerMask m_PrepassLayerMask;

		[SerializeField]
		private LayerMask m_OpaqueLayerMask;

		[SerializeField]
		private LayerMask m_TransparentLayerMask;

		[SerializeField]
		private StencilStateData m_DefaultStencilState;

		[SerializeField]
		private bool m_ShadowTransparentReceive;

		[SerializeField]
		private RenderingMode m_RenderingMode;

		[SerializeField]
		private DepthPrimingMode m_DepthPrimingMode;

		[SerializeField]
		private CopyDepthMode m_CopyDepthMode;

		[SerializeField]
		private DepthFormat m_DepthAttachmentFormat;

		[SerializeField]
		private DepthFormat m_DepthTextureFormat;

		[SerializeField]
		private bool m_AccurateGbufferNormals;

		[SerializeField]
		private IntermediateTextureMode m_IntermediateTextureMode;

		[NonSerialized]
		private bool m_StripShadowsOffVariants;

		[NonSerialized]
		private bool m_StripAdditionalLightOffVariants;

		public LayerMask prepassLayerMask
		{
			get
			{
				//IL_0002: Unknown result type (might be due to invalid IL or missing references)
				//IL_0008: Unknown result type (might be due to invalid IL or missing references)
				return default(LayerMask);
			}
			set
			{
			}
		}

		public LayerMask opaqueLayerMask
		{
			get
			{
				//IL_0002: Unknown result type (might be due to invalid IL or missing references)
				//IL_0008: Unknown result type (might be due to invalid IL or missing references)
				return default(LayerMask);
			}
			set
			{
			}
		}

		public LayerMask transparentLayerMask
		{
			get
			{
				//IL_0002: Unknown result type (might be due to invalid IL or missing references)
				//IL_0008: Unknown result type (might be due to invalid IL or missing references)
				return default(LayerMask);
			}
			set
			{
			}
		}

		public StencilStateData defaultStencilState
		{
			get
			{
				return null;
			}
			set
			{
			}
		}

		public bool shadowTransparentReceive
		{
			get
			{
				return false;
			}
			set
			{
			}
		}

		public RenderingMode renderingMode
		{
			get
			{
				return RenderingMode.Forward;
			}
			set
			{
			}
		}

		public DepthPrimingMode depthPrimingMode
		{
			get
			{
				return DepthPrimingMode.Disabled;
			}
			set
			{
			}
		}

		public CopyDepthMode copyDepthMode
		{
			get
			{
				return CopyDepthMode.AfterOpaques;
			}
			set
			{
			}
		}

		public DepthFormat depthAttachmentFormat
		{
			get
			{
				return DepthFormat.Default;
			}
			set
			{
			}
		}

		public DepthFormat depthTextureFormat
		{
			get
			{
				return DepthFormat.Default;
			}
			set
			{
			}
		}

		public bool accurateGbufferNormals
		{
			get
			{
				return false;
			}
			set
			{
			}
		}

		public IntermediateTextureMode intermediateTextureMode
		{
			get
			{
				return IntermediateTextureMode.Auto;
			}
			set
			{
			}
		}

		public bool usesDeferredLighting
		{
			get
			{
				return false;
			}
		}

		public bool usesClusterLightLoop
		{
			get
			{
				return false;
			}
		}

		internal override bool stripShadowsOffVariants
		{
			get
			{
				return false;
			}
			set
			{
			}
		}

		internal override bool stripAdditionalLightOffVariants
		{
			get
			{
				return false;
			}
			set
			{
			}
		}

		protected override ScriptableRenderer Create()
		{
			return null;
		}

		protected override void OnEnable()
		{
		}

		private void ReloadAllNullProperties()
		{
		}

		void ISerializationCallbackReceiver.OnBeforeSerialize()
		{
		}

		void ISerializationCallbackReceiver.OnAfterDeserialize()
		{
		}
	}
}
