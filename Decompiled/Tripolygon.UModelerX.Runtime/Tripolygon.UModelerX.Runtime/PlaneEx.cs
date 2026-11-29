using System;
using UnityEngine;

namespace Tripolygon.UModelerX.Runtime;

[Serializable]
public struct PlaneEx
{
	[SerializeField]
	private Vector3 normal = default;

	[SerializeField]
	private float distance = 0f;

	[NonSerialized]
	private Matrix4x4Ex axisMatrix = default;

	[NonSerialized]
	private Vector3 forward = default;

	[NonSerialized]
	private Vector3 right = default;

	public static PlaneEx DefaultPlane;

	public bool IsValid { get; private set; } = false;

	public Vector3 Normal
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

	public Vector3 Forward
	{
		get
		{
			//IL_0002: Unknown result type (might be due to invalid IL or missing references)
			//IL_0008: Unknown result type (might be due to invalid IL or missing references)
			return default;
		}
	}

	public Vector3 Right
	{
		get
		{
			//IL_0002: Unknown result type (might be due to invalid IL or missing references)
			//IL_0008: Unknown result type (might be due to invalid IL or missing references)
			return default;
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

	public override string ToString()
	{
		return null;
	}

	public PlaneEx(Vector3 a, Vector3 b, Vector3 c)
	{
		//IL_0003: Unknown result type (might be due to invalid IL or missing references)
		//IL_0009: Unknown result type (might be due to invalid IL or missing references)
		//IL_000a: Unknown result type (might be due to invalid IL or missing references)
		//IL_002c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0032: Unknown result type (might be due to invalid IL or missing references)
		//IL_0033: Unknown result type (might be due to invalid IL or missing references)
		//IL_003b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0041: Unknown result type (might be due to invalid IL or missing references)
		//IL_0042: Unknown result type (might be due to invalid IL or missing references)
	}

	public PlaneEx(Vector3 inNormal, Vector3 inPoint)
	{
		//IL_0003: Unknown result type (might be due to invalid IL or missing references)
		//IL_0009: Unknown result type (might be due to invalid IL or missing references)
		//IL_000a: Unknown result type (might be due to invalid IL or missing references)
		//IL_002c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0032: Unknown result type (might be due to invalid IL or missing references)
		//IL_0033: Unknown result type (might be due to invalid IL or missing references)
		//IL_003b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0041: Unknown result type (might be due to invalid IL or missing references)
		//IL_0042: Unknown result type (might be due to invalid IL or missing references)
	}

	public PlaneEx(Vector3 inNormal, float d)
	{
		//IL_0003: Unknown result type (might be due to invalid IL or missing references)
		//IL_0009: Unknown result type (might be due to invalid IL or missing references)
		//IL_000a: Unknown result type (might be due to invalid IL or missing references)
		//IL_002c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0032: Unknown result type (might be due to invalid IL or missing references)
		//IL_0033: Unknown result type (might be due to invalid IL or missing references)
		//IL_003b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0041: Unknown result type (might be due to invalid IL or missing references)
		//IL_0042: Unknown result type (might be due to invalid IL or missing references)
	}

	public static bool operator ==(PlaneEx a, PlaneEx b)
	{
		return false;
	}

	public static bool operator !=(PlaneEx a, PlaneEx b)
	{
		return false;
	}

	public void SetPlaneEx(Vector3 inNormal, Vector3 inPoint)
	{
	}

	public bool Rayhit(Vector3 origin, Vector3 direction, out float t, bool excludeBackface = false)
	{
		t = default;
		return false;
	}

	public bool Rayhit(Ray ray, out float t)
	{
		t = default;
		return false;
	}

	public float CalcDistanceToPoint(Vector3 pt)
	{
		return 0f;
	}

	public Vector2 ToPlaneCoord(Vector3 pos)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		return default;
	}

	public Vector3 ToPlaneCoord3D(Vector3 pos)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		return default;
	}

	public Vector3 FromPlaneCoord(Vector2 pos)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		return default;
	}

	public Vector3 ClosestOnPlane(Vector3 pos)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		return default;
	}

	public bool IsEquivalent(PlaneEx plane)
	{
		return false;
	}

	public bool IsReverseEquivalent(PlaneEx plane)
	{
		return false;
	}

	private Matrix4x4Ex GetAxisMatrix()
	{
		return default;
	}

	public void CheckValid()
	{
	}

	private void CalcAxisMatrix()
	{
	}

	public override bool Equals(object obj)
	{
		return false;
	}

	public override int GetHashCode()
	{
		return 0;
	}
}
