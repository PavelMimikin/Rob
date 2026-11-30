using System.Numerics;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;

namespace Models.MathUtils
{
	public static class AABBExtension
	{
		[MethodImpl(MethodImplOptions.AggressiveInlining)]
		public static AABB CalculateBoxAABB([In][IsReadOnly] ref Vector3 position, [In][IsReadOnly] ref Quaternion orientation, float width, float height, float length)
		{
			return default(AABB);
		}

		[MethodImpl(MethodImplOptions.AggressiveInlining)]
		public static void CalculateBoxAABB([In][IsReadOnly] ref Vector3 position, [In][IsReadOnly] ref Quaternion orientation, float width, float height, float length, out float minX, out float minY, out float minZ, out float maxX, out float maxY, out float maxZ)
		{
			minX = default(float);
			minY = default(float);
			minZ = default(float);
			maxX = default(float);
			maxY = default(float);
			maxZ = default(float);
		}

		[MethodImpl(MethodImplOptions.AggressiveInlining)]
		public static AABB CalculateFromOBB([In][IsReadOnly] ref OBB obb)
		{
			return default(AABB);
		}

		[MethodImpl(MethodImplOptions.AggressiveInlining)]
		public static AABB CalculateCapsuleAABB([In][IsReadOnly] ref Vector3 position, [In][IsReadOnly] ref Quaternion orientation, float length, float radius)
		{
			return default(AABB);
		}
	}
}
