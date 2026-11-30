using System.Numerics;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using Models.Physics.SphereCast.Data;

namespace Models.Physics.SphereCast
{
	public static class SphereCastNarrowPhaseFilter
	{
		public static void RemoveContactsByNormalToSourceCos(SphereCastResult result, [In][IsReadOnly] ref Vector3 source, float minCos)
		{
		}

		public static void SortByDistanceAndNormalToSourceCos(SphereCastResult result, [In][IsReadOnly] ref Vector3 source, float contactDistanceEqualityEps)
		{
		}

		public static bool TryGetClosestHit(SphereCastResult result, out SphereCastHit closestHit)
		{
			closestHit = default(SphereCastHit);
			return false;
		}
	}
}
