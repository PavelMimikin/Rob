using System;

namespace UnityEngine.Rendering;

[Serializable]
[GenerateHLSL(PackingRules.Exact, true, false, false, 1, false, false, false, -1, ".\\Library\\PackageCache\\com.unity.render-pipelines.core@43eeb73e554f\\Runtime\\PostProcessing\\LensFlareDataSRP.cs")]
public enum SRPLensFlareType
{
	Image,
	Circle,
	Polygon,
	Ring,
	LensFlareDataSRP
}
