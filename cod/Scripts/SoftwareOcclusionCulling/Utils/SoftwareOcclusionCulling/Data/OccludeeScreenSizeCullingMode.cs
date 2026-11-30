using System;

namespace Utils.SoftwareOcclusionCulling.Data
{
	[Serializable]
	public enum OccludeeScreenSizeCullingMode
	{
		None = 0,
		CulledOrdinary = 1,
		CulledHidingObject = 2
	}
}
