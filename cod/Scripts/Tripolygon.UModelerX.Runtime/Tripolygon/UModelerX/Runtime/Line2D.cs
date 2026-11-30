using UnityEngine;

namespace Tripolygon.UModelerX.Runtime
{
	public class Line2D
	{
		private Vector2 lineV0;

		private Vector2 lineV1;

		private Vector2 direction;

		private Vector2 normal;

		private float distance;

		public Vector2 Normal
		{
			get
			{
				//IL_0002: Unknown result type (might be due to invalid IL or missing references)
				//IL_0008: Unknown result type (might be due to invalid IL or missing references)
				return default(Vector2);
			}
			set
			{
			}
		}

		public float Distance
		{
			get
			{
				return 0f;
			}
			set
			{
			}
		}

		public Vector2 LineV0
		{
			get
			{
				//IL_0002: Unknown result type (might be due to invalid IL or missing references)
				//IL_0008: Unknown result type (might be due to invalid IL or missing references)
				return default(Vector2);
			}
		}

		public Vector2 LineV1
		{
			get
			{
				//IL_0002: Unknown result type (might be due to invalid IL or missing references)
				//IL_0008: Unknown result type (might be due to invalid IL or missing references)
				return default(Vector2);
			}
		}

		public Line2D(Vector2 v0, Vector2 v1)
		{
		}

		public void Set(ref Vector2 v0, ref Vector2 v1)
		{
		}

		public float GetDistance(Vector2 pos)
		{
			return 0f;
		}

		public bool Intersect(Line2D line, out Vector2 intersection)
		{
			//IL_0001: Unknown result type (might be due to invalid IL or missing references)
			intersection = default(Vector2);
			return false;
		}

		public bool Raycast(Ray ray, out Vector2 pos, out float t)
		{
			//IL_0001: Unknown result type (might be due to invalid IL or missing references)
			pos = default(Vector2);
			t = default(float);
			return false;
		}

		public bool RayHit(Vector2 origin, Vector2 direction, out Vector2 pos, out float t)
		{
			//IL_0001: Unknown result type (might be due to invalid IL or missing references)
			pos = default(Vector2);
			t = default(float);
			return false;
		}

		public bool Ray2DIntersect(Ray2D ray, out Vector2 intersection, out float intersectDistance, out float t)
		{
			//IL_0001: Unknown result type (might be due to invalid IL or missing references)
			intersection = default(Vector2);
			intersectDistance = default(float);
			t = default(float);
			return false;
		}

		public bool Ray2DIntersectAllowReverseRay(Ray2D ray, out Vector2 intersection, out float intersectDistance, out float t)
		{
			//IL_0001: Unknown result type (might be due to invalid IL or missing references)
			intersection = default(Vector2);
			intersectDistance = default(float);
			t = default(float);
			return false;
		}
	}
}
