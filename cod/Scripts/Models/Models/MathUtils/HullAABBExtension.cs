using System;
using System.Numerics;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using Models.Physics.Shapes.Data.Hull;
using Unity.Mathematics;

namespace Models.MathUtils
{
	public static class HullAABBExtension
	{
		public const float BoundingBoxExtension = 0.001f;

		public static void CalculateLocalBoundingBox(int vertexCount, [In][IsReadOnly] ref ReadOnlySpan<float3> vertices, out float3 localBoundingBoxPosition, out float3 localBoundingBoxSize)
		{
			localBoundingBoxPosition = default(float3);
			localBoundingBoxSize = default(float3);
		}

		[MethodImpl(MethodImplOptions.AggressiveInlining)]
		public static AABB CalculateFastAABB([In][IsReadOnly] ref Vector3 position, [In][IsReadOnly] ref Quaternion orientation, [In][IsReadOnly] ref HullShapeData hull)
		{
			return default(AABB);
		}
	}
}
