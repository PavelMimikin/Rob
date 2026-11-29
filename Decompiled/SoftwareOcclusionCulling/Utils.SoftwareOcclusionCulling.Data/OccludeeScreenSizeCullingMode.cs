using System;

namespace Utils.SoftwareOcclusionCulling.Data;

[Serializable]
public enum OccludeeScreenSizeCullingMode
{
	None,
	CulledOrdinary,
	CulledHidingObject
}
