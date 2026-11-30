using System;

namespace Utils.InstancedRendering.Data
{
	[Serializable]
	public struct Instance : IComparable<Instance>
	{
		public int ID;

		public float Distance;

		public float LODFade;

		public float SmoothAppearFactor;

		public Instance(int id, float distance, float lodFade = 1f, float smoothAppearFactor = 0f)
		{
			ID = 0;
			Distance = 0f;
			LODFade = 0f;
			SmoothAppearFactor = 0f;
		}

		public int CompareTo(Instance other)
		{
			return 0;
		}
	}
}
