namespace UnityEngine.Rendering.Universal;

[GenerateHLSL(PackingRules.Exact, true, false, false, 1, false, false, false, -1, ".\\Packages\\com.unity.render-pipelines.universal\\ShaderLibrary\\Debug\\DebugViewEnums.cs")]
public enum DebugMipInfoMode
{
	None,
	MipStreamingPerformance,
	MipStreamingStatus,
	MipStreamingActivity,
	MipStreamingPriority,
	MipCount,
	MipRatio
}
