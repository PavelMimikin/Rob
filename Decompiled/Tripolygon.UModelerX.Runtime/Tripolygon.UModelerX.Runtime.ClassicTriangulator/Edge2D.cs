using UnityEngine;

namespace Tripolygon.UModelerX.Runtime.ClassicTriangulator;

public struct Edge2D(Vector2 _p0, Vector2 _p1)
{
	public Vector2 p0 = default;

	public Vector2 p1 = default;

	public Vector3 this[int index]
	{
		get
		{
			//IL_0002: Unknown result type (might be due to invalid IL or missing references)
			//IL_0008: Unknown result type (might be due to invalid IL or missing references)
			return default;
		}
		set
		{
		}
	}

	public float SquaredDistanceToPoint(Vector2 point)
	{
		return 0f;
	}

	public bool FindIntersection(Edge2D edge, out Vector2 out_intersection)
	{
		//IL_0001: Unknown result type (might be due to invalid IL or missing references)
		out_intersection = default;
		return false;
	}

	public bool Contains(Vector2 pos)
	{
		return false;
	}

	public bool IsInside(Vector2 pos)
	{
		return false;
	}
}
