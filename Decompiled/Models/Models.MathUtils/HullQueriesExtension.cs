using Models.Physics.Shapes.Data.Hull;
using Unity.Collections;
using Unity.Mathematics;

namespace Models.MathUtils;

public static class HullQueriesExtension
{
	public static bool FaceRaycast(in HullShapeData hull, int faceIndex, in float3 rayFromInHullSpace, in float3 rayDirectionInHullSpace, float rayLength, out float3 intersectionPointInHullSpace, out float3 intersectionNormalInHullSpace, out float intersectionDistance)
	{
		intersectionPointInHullSpace = default;
		intersectionNormalInHullSpace = default;
		intersectionDistance = default;
		return false;
	}

	public static bool FaceSphereCast(in HullShapeData hull, int faceIndex, in float3 castFromInHullSpace, in float3 castDirectionInHullSpace, float castLength, float castRadius, ref NativeHashSet<int> edgesForPass2, out float3 contactPositionInHullSpace, out float3 contactNormalInHullSpace, out float contactDistance)
	{
		contactPositionInHullSpace = default;
		contactNormalInHullSpace = default;
		contactDistance = default;
		return false;
	}

	public static bool EdgeSphereCast(in HullShapeData hull, int edgeIndex, in float3 castFromInHullSpace, in float3 castDirectionInHullSpace, float castLength, float castRadius, bool isHitCheckOnly, out float3 contactPositionInHullSpace, out float3 contactNormalInHullSpace, out float contactDistance)
	{
		contactPositionInHullSpace = default;
		contactNormalInHullSpace = default;
		contactDistance = default;
		return false;
	}

	private static bool IsPointInsideHullFace(in HullShapeData hull, int faceIndex, in float3 point)
	{
		return false;
	}
}
