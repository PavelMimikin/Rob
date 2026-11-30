using System.Collections.Generic;
using Models.Models.PhysicsScene;
using Models.Physics.PhysicsBodies;

namespace Game.Battle.Markers.Spectator
{
	public static class SpectatorMarkerRules
	{
		public static bool IsTrigger(IBattleEntitiesModel battleEntitiesModel, PhysicsSceneModel physicsSceneModel, HashSet<PhysicsBodyId> bodies)
		{
			return false;
		}

		private static bool IsBodiesTouching(PhysicsSceneModel physicsSceneModel, HashSet<PhysicsBodyId> bodies, PhysicsBodyId targetBodyId)
		{
			return false;
		}
	}
}
