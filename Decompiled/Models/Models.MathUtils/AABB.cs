using System.Numerics;
using References.Attributes;

namespace Models.MathUtils;

[BinarySerializable]
public readonly struct AABB(Vector3 min, Vector3 max)
{
	public Vector3 Min { get; } = default;

	public Vector3 Max { get; } = default;

	public Vector3 Center => default;

	public Vector3 Size => default;

	public float GetPerimeter()
	{
		return 0f;
	}

	public AABB GetUnion(AABB other)
	{
		return default;
	}

	public bool Contains(AABB other)
	{
		return false;
	}

	public bool Overlaps(AABB other)
	{
		return false;
	}

	public bool Overlaps(float otherMinX, float otherMinY, float otherMinZ, float otherMaxX, float otherMaxY, float otherMaxZ)
	{
		return false;
	}

	public AABB Extend(float minX, float minY, float minZ, float maxX, float maxY, float maxZ)
	{
		return default;
	}

	public bool Contains(Vector3 point)
	{
		return false;
	}
}
