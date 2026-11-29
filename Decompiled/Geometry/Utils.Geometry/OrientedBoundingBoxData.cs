using System;
using Unity.Mathematics;
using UnityEngine;

namespace Utils.Geometry;

[Serializable]
public struct OrientedBoundingBoxData : IEquatable<OrientedBoundingBoxData>
{
	public float3 Position = default;

	public quaternion Rotation = default;

	public float3 Scale = default;

	public OrientedBoundingBoxData(Bounds bounds)
	{
	}

	public OrientedBoundingBoxData(Vector3 position, Quaternion rotation, Vector3 size)
	{
	}

	public OrientedBoundingBoxData(Transform transform)
	{
	}

	public OrientedBoundingBoxData(Transform transform, Bounds meshBounds)
	{
	}

	public OrientedBoundingBoxData(Transform transform, BoxCollider boxCollider)
	{
	}

	public readonly float4x4 CalculateTRS()
	{
		return default;
	}

	public bool Equals(OrientedBoundingBoxData other)
	{
		return false;
	}

	public override bool Equals(object obj)
	{
		return false;
	}

	public override int GetHashCode()
	{
		return 0;
	}

	public static bool operator ==(OrientedBoundingBoxData a, OrientedBoundingBoxData b)
	{
		return false;
	}

	public static bool operator !=(OrientedBoundingBoxData a, OrientedBoundingBoxData b)
	{
		return false;
	}
}
