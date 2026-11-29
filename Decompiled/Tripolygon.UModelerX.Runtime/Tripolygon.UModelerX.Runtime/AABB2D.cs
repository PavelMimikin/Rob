using System;
using UnityEngine;

namespace Tripolygon.UModelerX.Runtime;

[Serializable]
public struct AABB2D
{
	[SerializeField]
	private Vector2Long min = default;

	[SerializeField]
	private Vector2Long max = default;

	[SerializeField]
	private bool collected = false;

	public Vector2Long Min => default;

	public Vector2Long Max => default;

	public bool Collected => false;

	public float radius => 0f;

	public AABB2D(Vector2Long inMin, Vector2Long inMax)
	{
	}

	public AABB2D Clone()
	{
		return default;
	}

	public void Reset()
	{
	}

	public void Add(Vector2Long v)
	{
	}

	public void Add(AABB2D AABB2D)
	{
	}

	public bool Contains(Vector2Long point, float space = 0f)
	{
		return false;
	}

	public bool Contains(AABB2D AABB2D)
	{
		return false;
	}

	public bool IsIntersectRect(AABB2D AABB2D)
	{
		return false;
	}

	public AABB2D Expand(Vector2Long v)
	{
		return default;
	}

	public Vector2Long GetCenter()
	{
		return default;
	}

	public Vector2Long GetSize()
	{
		return default;
	}
}
