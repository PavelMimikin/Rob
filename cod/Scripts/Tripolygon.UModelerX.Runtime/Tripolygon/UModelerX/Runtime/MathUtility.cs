using System.Collections.Generic;
using UnityEngine;

namespace Tripolygon.UModelerX.Runtime
{
	public class MathUtility
	{
		public static Vector2 Rotate(Vector2 vector, float angleDeg)
		{
			//IL_0002: Unknown result type (might be due to invalid IL or missing references)
			//IL_0008: Unknown result type (might be due to invalid IL or missing references)
			return default(Vector2);
		}

		public static Vector2 AngleToDirection(float angleDegrees)
		{
			//IL_0002: Unknown result type (might be due to invalid IL or missing references)
			//IL_0008: Unknown result type (might be due to invalid IL or missing references)
			return default(Vector2);
		}

		public static Vector2 GetSnapPixel(Vector2 pos, Vector2 snapSize, bool centerPixel)
		{
			//IL_0002: Unknown result type (might be due to invalid IL or missing references)
			//IL_0008: Unknown result type (might be due to invalid IL or missing references)
			return default(Vector2);
		}

		public static Vector2 GetSnapPos(Vector2 pos, float snapSize)
		{
			//IL_0002: Unknown result type (might be due to invalid IL or missing references)
			//IL_0008: Unknown result type (might be due to invalid IL or missing references)
			return default(Vector2);
		}

		public static bool Rayhit(Ray ray, Vector3d triangleV0, Vector3d triangleV1, Vector3d triangleV2, out double dist, bool hitBackDirection = true)
		{
			dist = default(double);
			return false;
		}

		public static bool Rayhit(Ray ray, Vector3 triangleV0, Vector3 triangleV1, Vector3 triangleV2, out float dist, bool hitBackDirection = true)
		{
			dist = default(float);
			return false;
		}

		public static bool FindClosestPosOnEdge(Vector3 pos, Vector3 edgeP0, Vector3 edgeP1, out Vector3 outClosestPos, out bool outBetweenEdge)
		{
			//IL_0001: Unknown result type (might be due to invalid IL or missing references)
			outClosestPos = default(Vector3);
			outBetweenEdge = default(bool);
			return false;
		}

		public static Vector3 FindClosestPosOnTriangle(Vector3 pos, Vector3 tri0, Vector3 tri1, Vector3 tri2)
		{
			//IL_0002: Unknown result type (might be due to invalid IL or missing references)
			//IL_0008: Unknown result type (might be due to invalid IL or missing references)
			return default(Vector3);
		}

		private int IntersectLineToLine(Vector3 v1, Vector3 v2, Vector3 v3, Vector3 v4, ref Vector3 r_i1, ref Vector3 r_i2)
		{
			return 0;
		}

		public static List<float> SolveQuadraticEquation(float a, float b, float c)
		{
			return null;
		}

		public static Vector3 GetBarycentricCoords(Vector3 position, Vector3 triangleP0, Vector3 triangleP1, Vector3 triangleP2)
		{
			//IL_0002: Unknown result type (might be due to invalid IL or missing references)
			//IL_0008: Unknown result type (might be due to invalid IL or missing references)
			return default(Vector3);
		}

		public static Vector3 GetBarycentricCoordsRemesh(Vector3 position, Vector3 triangleP0, Vector3 triangleP1, Vector3 triangleP2)
		{
			//IL_0002: Unknown result type (might be due to invalid IL or missing references)
			//IL_0008: Unknown result type (might be due to invalid IL or missing references)
			return default(Vector3);
		}

		public static Vector3 GetDoubleBarycentricCoords(Vector3 position, Vector3[] trianglePosition)
		{
			//IL_0002: Unknown result type (might be due to invalid IL or missing references)
			//IL_0008: Unknown result type (might be due to invalid IL or missing references)
			return default(Vector3);
		}

		public static bool Ray2DIntersection(Ray2D ray1, Ray2D ray2, out Vector2 intersection)
		{
			//IL_0001: Unknown result type (might be due to invalid IL or missing references)
			intersection = default(Vector2);
			return false;
		}

		private static double Cross(Vector2 u, Vector2 v)
		{
			return 0.0;
		}

		public static double Dot(Vector2 lhs, Vector2 rhs)
		{
			return 0.0;
		}

		private static bool PointOnSegment(Vector2 p, Vector2 a, Vector2 b, float epsilon)
		{
			return false;
		}

		public static bool IsPointInTriangle2D(Vector2 position, Vector2 triangleV0, Vector2 triangleV1, Vector2 triangleV2)
		{
			return false;
		}
	}
}
