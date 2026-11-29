using System;

namespace UnityEngine.Rendering;

[GenerateHLSL(PackingRules.Exact, true, false, false, 1, false, false, false, -1, ".\\Library\\PackageCache\\com.unity.render-pipelines.core@43eeb73e554f\\Runtime\\Lighting\\ProbeVolume\\ShaderVariablesProbeVolumes.cs")]
public enum APVLeakReductionMode
{
	None = 0,
	Performance = 1,
	Quality = 2,
	[Obsolete("Performance #from(6000.0)")]
	ValidityBased = Performance,
	[Obsolete("Quality #from(6000.0)")]
	ValidityAndNormalBased = Quality
}
