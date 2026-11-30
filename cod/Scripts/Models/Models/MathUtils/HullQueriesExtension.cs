using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using Models.Physics.Shapes.Data.Hull;
using Unity.Collections;
using Unity.Mathematics;

namespace Models.MathUtils
{
	public static class HullQueriesExtension
	{
		public static bool FaceRaycast([In][IsReadOnly] ref HullShapeData hull, int faceIndex, [In][IsReadOnly] ref float3 rayFromInHullSpace, [In][IsReadOnly] ref float3 rayDirectionInHullSpace, float rayLength, out float3 intersectionPointInHullSpace, out float3 intersectionNormalInHullSpace, out float intersectionDistance)
		{
			intersectionPointInHullSpace = default(float3);
			intersectionNormalInHullSpace = default(float3);
			intersectionDistance = default(float);
			return false;
		}

		public static bool FaceSphereCast([In][IsReadOnly] ref HullShapeData hull, int faceIndex, [In][IsReadOnly] ref float3 castFromInHullSpace, [In][IsReadOnly] ref float3 castDirectionInHullSpace, float castLength, float castRadius, ref NativeHashSet<int> edgesForPass2, out float3 contactPositionInHullSpace, out float3 contactNormalInHullSpace, out float contactDistance)
		{
			contactPositionInHullSpace = default(float3);
			contactNormalInHullSpace = default(float3);
			contactDistance = default(float);
			return false;
		}

		public static bool EdgeSphereCast([In][IsReadOnly] ref HullShapeData hull, int edgeIndex, [In][IsReadOnly] ref float3 castFromInHullSpace, [In][IsReadOnly] ref float3 castDirectionInHullSpace, float castLength, float castRadius, bool isHitCheckOnly, out float3 contactPositionInHullSpace, out float3 contactNormalInHullSpace, out float contactDistance)
		{
			contactPositionInHullSpace = default(float3);
			contactNormalInHullSpace = default(float3);
			contactDistance = default(float);
			return false;
		}

		private static bool IsPointInsideHullFace([In][IsReadOnly] ref HullShapeData hull, int faceIndex, [In][IsReadOnly] ref float3 point)
		{
			return false;
		}
	}
}
