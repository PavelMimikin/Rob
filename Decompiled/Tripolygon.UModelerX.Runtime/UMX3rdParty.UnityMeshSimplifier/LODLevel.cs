using System;
using UnityEngine;
using UnityEngine.Rendering;

namespace UMX3rdParty.UnityMeshSimplifier;

[Serializable]
public struct LODLevel
{
	[SerializeField]
	[Range(0f, 1f)]
	[Tooltip("The screen relative height to use for the transition.")]
	private float screenRelativeTransitionHeight = 0f;

	[SerializeField]
	[Range(0f, 1f)]
	[Tooltip("The width of the cross-fade transition zone (proportion to the current LOD's whole length).")]
	private float fadeTransitionWidth = 0f;

	[SerializeField]
	[Range(0f, 1f)]
	[Tooltip("The desired quality for this level.")]
	private float quality = 0f;

	[SerializeField]
	[Tooltip("If all renderers and meshes under this level should be combined into one, where possible.")]
	private bool combineMeshes = false;

	[SerializeField]
	[Tooltip("If all sub-meshes should be combined into one, where possible.")]
	private bool combineSubMeshes = false;

	[SerializeField]
	[Tooltip("The renderers used in this level.")]
	private Renderer[] renderers = null;

	[SerializeField]
	[Tooltip("The skin quality to use for renderers on this level.")]
	private SkinQuality skinQuality = (SkinQuality)0;

	[SerializeField]
	[Tooltip("The shadow casting mode for renderers on this level.")]
	private ShadowCastingMode shadowCastingMode = (ShadowCastingMode)0;

	[SerializeField]
	[Tooltip("If renderers on this level should receive shadows.")]
	private bool receiveShadows = false;

	[SerializeField]
	[Tooltip("The motion vector generation mode for renderers on this level.")]
	private MotionVectorGenerationMode motionVectorGenerationMode = (MotionVectorGenerationMode)0;

	[SerializeField]
	[Tooltip("If renderers on this level should use skinned motion vectors.")]
	private bool skinnedMotionVectors = false;

	[SerializeField]
	[Tooltip("The light probe usage for renderers on this level.")]
	private LightProbeUsage lightProbeUsage = (LightProbeUsage)0;

	[SerializeField]
	[Tooltip("The reflection probe usage for renderers on this level.")]
	private ReflectionProbeUsage reflectionProbeUsage = (ReflectionProbeUsage)0;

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
	}

	public LODLevel(float screenRelativeTransitionHeight, float fadeTransitionWidth, float quality, bool combineMeshes, bool combineSubMeshes)
	{
		//IL_0038: Unknown result type (might be due to invalid IL or missing references)
		//IL_003f: Unknown result type (might be due to invalid IL or missing references)
		//IL_004d: Unknown result type (might be due to invalid IL or missing references)
		//IL_005b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0062: Unknown result type (might be due to invalid IL or missing references)
	}

	public LODLevel(float screenRelativeTransitionHeight, float fadeTransitionWidth, float quality, bool combineMeshes, bool combineSubMeshes, Renderer[] renderers)
	{
		//IL_0038: Unknown result type (might be due to invalid IL or missing references)
		//IL_003f: Unknown result type (might be due to invalid IL or missing references)
		//IL_004d: Unknown result type (might be due to invalid IL or missing references)
		//IL_005b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0062: Unknown result type (might be due to invalid IL or missing references)
	}
}
