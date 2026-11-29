using System;
using System.Numerics;
using System.Runtime.CompilerServices;
using Models.Physics.Shapes.Data.Hull;
using Unity.Mathematics;

namespace Models.MathUtils;

public static class HullAABBExtension
{
	public const float BoundingBoxExtension = 0.001f;

	public static void CalculateLocalBoundingBox(int vertexCount, in ReadOnlySpan<float3> vertices, out float3 localBoundingBoxPosition, out float3 localBoundingBoxSize)
	{
		localBoundingBoxPosition = default;
		localBoundingBoxSize = default;
	}

	[MethodImpl(MethodImplOptions.AggressiveInlining)]
	public static AABB CalculateFastAABB(in Vector3 position, in Quaternion orientation, in HullShapeData hull)
	{
		return default;
	}
}
