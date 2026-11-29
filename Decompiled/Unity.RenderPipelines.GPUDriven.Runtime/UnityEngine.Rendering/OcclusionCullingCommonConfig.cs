namespace UnityEngine.Rendering;

[GenerateHLSL(PackingRules.Exact, true, false, false, 1, false, false, false, -1, ".\\Library\\PackageCache\\com.unity.render-pipelines.core@43eeb73e554f\\Runtime\\GPUDriven\\OcclusionCullingCommon.cs")]
internal enum OcclusionCullingCommonConfig
{
	MaxOccluderMips = 8,
	MaxOccluderSilhouettePlanes = 6,
	MaxSubviewsPerView = MaxOccluderSilhouettePlanes,
	DebugPyramidOffset = 4
}
