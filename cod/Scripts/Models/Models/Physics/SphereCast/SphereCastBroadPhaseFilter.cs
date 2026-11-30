using Models.Models.PhysicsBodies;
using Models.Physics.BroadPhase.BroadPhaseCallbacks;
using Models.Physics.BroadPhase.Utils;
using Models.Physics.PhysicsBodies;
using Models.Physics.Scene;
using Models.Physics.SphereCast.Data;

namespace Models.Physics.SphereCast
{
	public static class SphereCastBroadPhaseFilter
	{
		private static readonly BroadPhaseContactInfo _broadPhaseContactInfo;

		public static void RemoveBrokenColliders(PhysicsBodiesModel physicsBodiesModel, SphereCastBroadPhaseResult result)
		{
		}

		public static void RemoveTakenLootObjects(PhysicsBodiesModel physicsBodiesModel, SphereCastBroadPhaseResult result)
		{
		}

		public static void RemoveBattleCharactersWithDisabledCollisionsVsNonStaticColliders(PhysicsBodiesModel physicsBodiesModel, SphereCastBroadPhaseResult result)
		{
		}

		public static void RemoveWater(PhysicsBodiesModel physicsBodiesModel, SphereCastBroadPhaseResult result)
		{
		}

		public static void RemoveDecorativeWater(PhysicsBodiesModel physicsBodiesModel, SphereCastBroadPhaseResult result)
		{
		}

		public static void RemoveBodiesWithoutCollision(IBroadPhaseCallback broadPhaseCallback, PhysicsBodyId bodyId1, int bodyType1, PhysicsData data, SphereCastBroadPhaseResult result)
		{
		}

		public static void RemoveSafeZoneRuntimeDynamicObstacles(PhysicsBodiesModel physicsBodiesModel, SphereCastBroadPhaseResult result)
		{
		}

		public static void RemoveAccessEntitiesDisabledColliders(PhysicsBodiesModel physicsBodiesModel, SphereCastBroadPhaseResult result)
		{
		}

		public static void RemoveNonMeleeTargets(PhysicsBodiesModel physicsBodiesModel, SphereCastBroadPhaseResult result)
		{
		}
	}
}
