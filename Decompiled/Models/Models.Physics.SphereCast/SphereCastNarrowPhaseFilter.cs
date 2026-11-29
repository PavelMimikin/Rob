using System.Numerics;
using Models.Physics.SphereCast.Data;

namespace Models.Physics.SphereCast;

public static class SphereCastNarrowPhaseFilter
{
	public static void RemoveContactsByNormalToSourceCos(SphereCastResult result, in Vector3 source, float minCos)
	{
	}

	public static void SortByDistanceAndNormalToSourceCos(SphereCastResult result, in Vector3 source, float contactDistanceEqualityEps)
	{
	}

	public static bool TryGetClosestHit(SphereCastResult result, out SphereCastHit closestHit)
	{
		closestHit = default;
		return false;
	}
}
