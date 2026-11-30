using System;

namespace KdTree.Math
{
	[Serializable]
	public class GeoMath : FloatMath
	{
		public override float DistanceSquaredBetweenPoints(float[] a, float[] b)
		{
			return 0f;
		}
	}
}
