using System;
using Unity.Mathematics;

namespace UnityEngine.Splines.ExtrusionShapes
{
	[Serializable]
	public sealed class Square : IExtrudeShape
	{
		private static readonly float2[] k_Sides;

		public int SideCount
		{
			get
			{
				return 0;
			}
		}

		public float2 GetPosition(float t, int index)
		{
			return default(float2);
		}
	}
}
