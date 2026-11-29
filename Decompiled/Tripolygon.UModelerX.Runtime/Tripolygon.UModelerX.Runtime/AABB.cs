using System;
using System.Collections.Generic;
using UnityEngine;

namespace Tripolygon.UModelerX.Runtime;

[Serializable]
public struct AABB
{
	[SerializeField]
	private Vector3 min = default;

	[SerializeField]
	private Vector3 max = default;

	[SerializeField]
	private bool collected = false;

	public Vector3 Min
	{
		get
		{
			//IL_0002: Unknown result type (might be due to invalid IL or missing references)
			//IL_0008: Unknown result type (might be due to invalid IL or missing references)
			return default;
		}
	}

	public Vector3 Max
	{
		get
		{
			//IL_0002: Unknown result type (might be due to invalid IL or missing references)
			//IL_0008: Unknown result type (might be due to invalid IL or missing references)
			return default;
		}
	}

	public bool Collected => false;

	public float radius => 0f;

	public AABB(Vector3 inMin, Vector3 inMax)
	{
		//IL_0003: Unknown result type (might be due to invalid IL or missing references)
		//IL_0009: Unknown result type (might be due to invalid IL or missing references)
		//IL_000a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0012: Unknown result type (might be due to invalid IL or missing references)
		//IL_0018: Unknown result type (might be due to invalid IL or missing references)
		//IL_0019: Unknown result type (might be due to invalid IL or missing references)
	}

	public AABB Clone()
	{
		return default;
	}

	public void Reset()
	{
	}

	public void Add(Vector3 v)
	{
	}

	public void Add(AABB aabb)
	{
	}

	public bool Contains(Vector3 point, float space = 0f)
	{
		return false;
	}

	public bool Contains2D(Vector3 point, float space = 0f)
	{
		return false;
	}

	public bool Contains(AABB aabb)
	{
		return false;
	}

	public bool IsIntersectBox(AABB aabb)
	{
		return false;
	}

	public bool IsIntersectBox2D(AABB aabb)
	{
		return false;
	}

	public AABB Expand(Vector3 v)
	{
		return default;
	}

	public Vector3 GetCenter()
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		return default;
	}

	public Vector3 GetSize()
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		return default;
	}

	public List<Vector3> GetMajorPoints()
	{
		return null;
	}

	public bool Rayhit(Ray ray, out float t)
	{
		t = default;
		return false;
	}
}
