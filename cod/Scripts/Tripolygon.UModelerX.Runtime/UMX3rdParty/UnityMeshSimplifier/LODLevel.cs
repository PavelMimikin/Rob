using System;
using UnityEngine;
using UnityEngine.Rendering;

namespace UMX3rdParty.UnityMeshSimplifier
{
	[Serializable]
	public struct LODLevel
	{
		[SerializeField]
		[Range(0f, 1f)]
		[Tooltip("The screen relative height to use for the transition.")]
		private float screenRelativeTransitionHeight;

		[SerializeField]
		[Range(0f, 1f)]
		[Tooltip("The width of the cross-fade transition zone (proportion to the current LOD's whole length).")]
		private float fadeTransitionWidth;

		[SerializeField]
		[Range(0f, 1f)]
		[Tooltip("The desired quality for this level.")]
		private float quality;

		[SerializeField]
		[Tooltip("If all renderers and meshes under this level should be combined into one, where possible.")]
		private bool combineMeshes;

		[SerializeField]
		[Tooltip("If all sub-meshes should be combined into one, where possible.")]
		private bool combineSubMeshes;

		[SerializeField]
		[Tooltip("The renderers used in this level.")]
		private Renderer[] renderers;

		[SerializeField]
		[Tooltip("The skin quality to use for renderers on this level.")]
		private SkinQuality skinQuality;

		[SerializeField]
		[Tooltip("The shadow casting mode for renderers on this level.")]
		private ShadowCastingMode shadowCastingMode;

		[SerializeField]
		[Tooltip("If renderers on this level should receive shadows.")]
		private bool receiveShadows;

		[SerializeField]
		[Tooltip("The motion vector generation mode for renderers on this level.")]
		private MotionVectorGenerationMode motionVectorGenerationMode;

		[SerializeField]
		[Tooltip("If renderers on this level should use skinned motion vectors.")]
		private bool skinnedMotionVectors;

		[SerializeField]
		[Tooltip("The light probe usage for renderers on this level.")]
		private LightProbeUsage lightProbeUsage;

		[SerializeField]
		[Tooltip("The reflection probe usage for renderers on this level.")]
		private ReflectionProbeUsage reflectionProbeUsage;

		public float ScreenRelativeTransitionHeight
		{
			get
			{
				return 0f;
			}
			set
			{
			}
		}

		public float FadeTransitionWidth
		{
			get
			{
				return 0f;
			}
			set
			{
			}
		}

		public float Quality
		{
			get
			{
				return 0f;
			}
			set
			{
			}
		}

		public bool CombineMeshes
		{
			get
			{
				return false;
			}
			set
			{
			}
		}

		public bool CombineSubMeshes
		{
			get
			{
				return false;
			}
			set
			{
			}
		}

		public Renderer[] Renderers
		{
			get
			{
				return null;
			}
			set
			{
			}
		}

		public SkinQuality SkinQuality
		{
			get
			{
				return (SkinQuality)0;
			}
			set
			{
			}
		}

		public ShadowCastingMode ShadowCastingMode
		{
			get
			{
				return (ShadowCastingMode)0;
			}
			set
			{
			}
		}

		public bool ReceiveShadows
		{
			get
			{
				return false;
			}
			set
			{
			}
		}

		public MotionVectorGenerationMode MotionVectorGenerationMode
		{
			get
			{
				return (MotionVectorGenerationMode)0;
			}
			set
			{
			}
		}

		public bool SkinnedMotionVectors
		{
			get
			{
				return false;
			}
			set
			{
			}
		}

		public LightProbeUsage LightProbeUsage
		{
			get
			{
				return (LightProbeUsage)0;
			}
			set
			{
			}
		}

		public ReflectionProbeUsage ReflectionProbeUsage
		{
			get
			{
				return (ReflectionProbeUsage)0;
			}
			set
			{
			}
		}

		public LODLevel(float screenRelativeTransitionHeight, float quality)
		{
			//IL_0038: Unknown result type (might be due to invalid IL or missing references)
			//IL_003f: Unknown result type (might be due to invalid IL or missing references)
			//IL_004d: Unknown result type (might be due to invalid IL or missing references)
			//IL_005b: Unknown result type (might be due to invalid IL or missing references)
			//IL_0062: Unknown result type (might be due to invalid IL or missing references)
			this.screenRelativeTransitionHeight = 0f;
			fadeTransitionWidth = 0f;
			this.quality = 0f;
			combineMeshes = false;
			combineSubMeshes = false;
			renderers = null;
			skinQuality = (SkinQuality)0;
			shadowCastingMode = (ShadowCastingMode)0;
			receiveShadows = false;
			motionVectorGenerationMode = (MotionVectorGenerationMode)0;
			skinnedMotionVectors = false;
			lightProbeUsage = (LightProbeUsage)0;
			reflectionProbeUsage = (ReflectionProbeUsage)0;
		}

		public LODLevel(float screenRelativeTransitionHeight, float fadeTransitionWidth, float quality, bool combineMeshes, bool combineSubMeshes)
		{
			//IL_0038: Unknown result type (might be due to invalid IL or missing references)
			//IL_003f: Unknown result type (might be due to invalid IL or missing references)
			//IL_004d: Unknown result type (might be due to invalid IL or missing references)
			//IL_005b: Unknown result type (might be due to invalid IL or missing references)
			//IL_0062: Unknown result type (might be due to invalid IL or missing references)
			this.screenRelativeTransitionHeight = 0f;
			this.fadeTransitionWidth = 0f;
			this.quality = 0f;
			this.combineMeshes = false;
			this.combineSubMeshes = false;
			renderers = null;
			skinQuality = (SkinQuality)0;
			shadowCastingMode = (ShadowCastingMode)0;
			receiveShadows = false;
			motionVectorGenerationMode = (MotionVectorGenerationMode)0;
			skinnedMotionVectors = false;
			lightProbeUsage = (LightProbeUsage)0;
			reflectionProbeUsage = (ReflectionProbeUsage)0;
		}

		public LODLevel(float screenRelativeTransitionHeight, float fadeTransitionWidth, float quality, bool combineMeshes, bool combineSubMeshes, Renderer[] renderers)
		{
			//IL_0038: Unknown result type (might be due to invalid IL or missing references)
			//IL_003f: Unknown result type (might be due to invalid IL or missing references)
			//IL_004d: Unknown result type (might be due to invalid IL or missing references)
			//IL_005b: Unknown result type (might be due to invalid IL or missing references)
			//IL_0062: Unknown result type (might be due to invalid IL or missing references)
			this.screenRelativeTransitionHeight = 0f;
			this.fadeTransitionWidth = 0f;
			this.quality = 0f;
			this.combineMeshes = false;
			this.combineSubMeshes = false;
			this.renderers = null;
			skinQuality = (SkinQuality)0;
			shadowCastingMode = (ShadowCastingMode)0;
			receiveShadows = false;
			motionVectorGenerationMode = (MotionVectorGenerationMode)0;
			skinnedMotionVectors = false;
			lightProbeUsage = (LightProbeUsage)0;
			reflectionProbeUsage = (ReflectionProbeUsage)0;
		}
	}
}
