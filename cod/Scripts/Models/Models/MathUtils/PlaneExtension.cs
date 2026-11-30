using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using Models.Physics.Shapes.Data.Common;
using Unity.Mathematics;

namespace Models.MathUtils
{
	public static class PlaneExtension
	{
		[MethodImpl(MethodImplOptions.AggressiveInlining)]
		public static PlaneData Transform([In][IsReadOnly] ref PlaneData plane, [In][IsReadOnly] ref float4x4 transformMatrix)
		{
			return default(PlaneData);
		}

		[MethodImpl(MethodImplOptions.AggressiveInlining)]
		public static void Transform([In][IsReadOnly] ref PlaneData plane, [In][IsReadOnly] ref float4x4 transformMatrix, out PlaneData result)
		{
			result = default(PlaneData);
		}

		[MethodImpl(MethodImplOptions.AggressiveInlining)]
		public static float SignedDistance([In][IsReadOnly] ref PlaneData plane, [In][IsReadOnly] ref float3 point)
		{
			return 0f;
		}

		[MethodImpl(MethodImplOptions.AggressiveInlining)]
		public static void BuildTrianglePlane([In][IsReadOnly] ref float3 a, [In][IsReadOnly] ref float3 b, [In][IsReadOnly] ref float3 c, out PlaneData plane)
		{
			plane = default(PlaneData);
		}
	}
}
