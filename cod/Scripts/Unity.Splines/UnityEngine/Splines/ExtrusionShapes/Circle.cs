using System;
using Unity.Mathematics;

namespace UnityEngine.Splines.ExtrusionShapes
{
	[Serializable]
	public sealed class Circle : IExtrudeShape
	{
		[SerializeField]
		[Min(2f)]
		private int m_Sides;

		private float m_Rads;

		public int SideCount
		{
			get
			{
				return 0;
			}
			set
			{
			}
		}

		public void Setup(ISpline path, int segmentCount)
		{
		}

		public float2 GetPosition(float t, int index)
		{
			return default(float2);
		}
	}
}
