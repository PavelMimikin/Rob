using System;

namespace Utils.InstancedRendering.Data
{
	[Serializable]
	public struct InstanceDrawData
	{
		public uint VisibleInstanceId;

		public float LODFade;

		public float SmoothAppearFactor;

		public InstanceDrawData(uint visibleInstanceId, float lodFade, float smoothAppearFactor)
		{
			VisibleInstanceId = 0u;
			LODFade = 0f;
			SmoothAppearFactor = 0f;
		}

		public static int Size()
		{
			return 0;
		}
	}
}
