using System.Collections.Generic;
using Unity.Mathematics;

namespace UnityEngine.Splines
{
	public static class SplineFactory
	{
		public static Spline CreateLinear(IList<float3> positions, bool closed = false)
		{
			return null;
		}

		public static Spline CreateLinear(IList<float3> positions, IList<quaternion> rotations, bool closed = false)
		{
			return null;
		}

		public static Spline CreateCatmullRom(IList<float3> positions, bool closed = false)
		{
			return null;
		}

		internal static Spline CreateCatmullRom(IList<float3> positions, IList<quaternion> rotations, bool closed = false)
		{
			return null;
		}

		public static Spline CreateRoundedSquare(float radius, float rounding)
		{
			return null;
		}

		public static Spline CreateHelix(float radius, float height, int revolutions)
		{
			return null;
		}

		public static Spline CreateRoundedCornerSquare(float size, float cornerRadius)
		{
			return null;
		}

		public static Spline CreateSquare(float size)
		{
			return null;
		}

		public static Spline CreateCircle(float radius)
		{
			return null;
		}

		public static Spline CreatePolygon(float edgeSize, int sides)
		{
			return null;
		}

		public static Spline CreateStarPolygon(float edgeSize, int corners, float concavity)
		{
			return null;
		}
	}
}
