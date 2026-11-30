using System.Collections.Generic;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using Models.HitBox.Data;
using Models.HitBox.SphereCast.Data;
using Models.MathUtils;
using Models.Physics.PhysicsBodies;

namespace Models.HitBox.SphereCast
{
	public static class HitBoxSphereCastBroadPhase
	{
		public static void ClearResult(HitBoxSphereCastBroadPhaseResult result)
		{
		}

		public static void Query(HitBoxesData data, [In][IsReadOnly] ref AABB bounds, HashSet<PhysicsBodyId> ignoreBodies, HitBoxSphereCastBroadPhaseResult result)
		{
		}

		private static void AddHitBoxToResult(HitBoxSphereCastBroadPhaseResult result, int hitBoxId, PhysicsBodyId bodyId)
		{
		}
	}
}
