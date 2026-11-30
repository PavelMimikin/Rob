using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using Models.Physics.Shapes.Data.Common;
using Unity.Mathematics;

namespace Models.MathUtils
{
	public static class PlaneQueriesExtension
	{
		public static bool Raycast([In][IsReadOnly] ref PlaneData plane, [In][IsReadOnly] ref float3 rayFromInPlaneSpace, [In][IsReadOnly] ref float3 rayDirectionInPlaneSpace, float rayLength, out float3 intersectionPointInPlaneSpace, out float3 intersectionNormalInPlaneSpace, out float intersectionDistance)
		{
			intersectionPointInPlaneSpace = default(float3);
			intersectionNormalInPlaneSpace = default(float3);
			intersectionDistance = default(float);
			return false;
		}

		public static bool SphereCast([In][IsReadOnly] ref PlaneData plane, [In][IsReadOnly] ref float3 castFromInPlaneSpace, [In][IsReadOnly] ref float3 castDirectionInPlaneSpace, float castLength, float castRadius, out float3 contactPositionInPlaneSpace, out float3 contactNormalInPlaneSpace, out float contactDistance)
		{
			contactPositionInPlaneSpace = default(float3);
			contactNormalInPlaneSpace = default(float3);
			contactDistance = default(float);
			return false;
		}
	}
}
