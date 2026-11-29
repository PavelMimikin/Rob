using System;
using Unity.Mathematics;

namespace Utils.Geometry;

public readonly struct OrientedBoundingRect(float2 position, quaternion rotation, float2 halfSize)
{
	public readonly float2 Position = default;

	public readonly float2 HalfSize = default;

	public readonly float2 AxisX = default;

	public readonly float2 AxisY = default;

	public bool Intersects(float2 rectMin, float2 rectMax)
	{
		return false;
	}

	private bool OverlapOnAxis(float2 axis, ReadOnlySpan<float2> vertices1, ReadOnlySpan<float2> vertices2)
	{
		return false;
	}

	private float2 GetInterval(float2 axis, ReadOnlySpan<float2> vertex)
	{
		return default;
	}

	private float4 GetBoundingRect()
	{
		return default;
	}

	private void GetVertices(Span<float2> vertices)
	{
	}

	public void DrawUsingGizmos(float positionY = 0f, float sizeY = 1f)
	{
	}
}
