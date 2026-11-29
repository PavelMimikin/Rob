using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using UnityEngine.Rendering;
using UnityEngine.XR;

namespace UnityEngine.Experimental.Rendering;

public static class XRSystem
{
	private static XRLayoutStack s_Layout;

	private static Func<XRPassCreateInfo, XRPass> s_PassAllocator;

	private static List<XRDisplaySubsystem> s_DisplayList;

	private static XRDisplaySubsystem s_Display;

	private static MSAASamples s_MSAASamples;

	private static float s_OcclusionMeshScaling;

	private static bool s_UseVisibilityMesh;

	private static Material s_OcclusionMeshMaterial;

	private static Material s_MirrorViewMaterial;

	private static Action<XRLayout, Camera> s_LayoutOverride;

	public static readonly XRPass emptyPass;

	public static bool displayActive => false;

	public static bool isHDRDisplayOutputActive => false;

	public static bool singlePassAllowed { get; set; }

	public static FoveatedRenderingCaps foveatedRenderingCaps
	{
		[CompilerGenerated]
		get
		{
			//IL_0000: Unknown result type (might be due to invalid IL or missing references)
			return field;
		}
		[CompilerGenerated]
		set
		{
			//IL_0000: Unknown result type (might be due to invalid IL or missing references)
			//IL_0001: Unknown result type (might be due to invalid IL or missing references)
			field = value;
		}
	}

	public static bool dumpDebugInfo { get; set; }

	public static XRDisplaySubsystem GetActiveDisplay()
	{
		return null;
	}

	public static void Initialize(Func<XRPassCreateInfo, XRPass> passAllocator, Shader occlusionMeshPS, Shader mirrorViewPS)
	{
	}

	public static void SetDisplayMSAASamples(MSAASamples msaaSamples)
	{
	}

	public static MSAASamples GetDisplayMSAASamples()
	{
		return (MSAASamples)0;
	}

	internal static void SetOcclusionMeshScale(float occlusionMeshScale)
	{
	}

	internal static float GetOcclusionMeshScale()
	{
		return 0f;
	}

	internal static void SetUseVisibilityMesh(bool useVisibilityMesh)
	{
	}

	internal static bool GetUseVisibilityMesh()
	{
		return false;
	}

	internal static void SetMirrorViewMode(int mirrorBlitMode)
	{
	}

	internal static int GetMirrorViewMode()
	{
		return 0;
	}

	public static void SetRenderScale(float renderScale)
	{
	}

	public static float GetRenderViewportScale()
	{
		return 0f;
	}

	public static float GetDynamicResolutionScale()
	{
		return 0f;
	}

	public static int ScaleTextureWidthForXR(RenderTexture texture)
	{
		return 0;
	}

	public static int ScaleTextureHeightForXR(RenderTexture texture)
	{
		return 0;
	}

	public static XRLayout NewLayout()
	{
		return null;
	}

	public static void EndLayout()
	{
	}

	public static void RenderMirrorView(CommandBuffer cmd, Camera camera)
	{
	}

	public static void Dispose()
	{
	}

	internal static void SetDisplayZRange(float zNear, float zFar)
	{
	}

	private static void SetLayoutOverride(Action<XRLayout, Camera> action)
	{
	}

	[RuntimeInitializeOnLoadMethod(/*Could not decode attribute arguments.*/)]
	private static void XRSystemInit()
	{
	}

	private static void RefreshDeviceInfo()
	{
	}

	internal static void CreateDefaultLayout(Camera camera, XRLayout layout)
	{
	}

	internal static void ReconfigurePass(XRPass xrPass, Camera camera)
	{
	}

	private static bool CanUseSinglePass(Camera camera, XRRenderPass renderPass)
	{
		return false;
	}

	private static XRView BuildView(XRRenderPass renderPass, XRRenderParameter renderParameter)
	{
		return default;
	}

	private static RenderTextureDescriptor XrRenderTextureDescToUnityRenderTextureDesc(RenderTextureDescriptor xrDesc)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		return default;
	}

	private static XRPassCreateInfo BuildPass(XRRenderPass xrRenderPass, ScriptableCullingParameters cullingParameters, XRLayout layout, bool isLastPass)
	{
		return default;
	}
}
