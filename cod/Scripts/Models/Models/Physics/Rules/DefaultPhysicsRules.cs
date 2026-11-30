using Models.Models.PhysicsBodies;
using Models.Physics.BroadPhase.BroadPhaseCallbacks;
using Models.Physics.NarrowPhase.NarrowPhaseCallbacks;

namespace Models.Physics.Rules
{
	public class DefaultPhysicsRules : IPhysicsRules
	{
		public IBroadPhaseCallback BuildBroadPhaseCallback(PhysicsBodiesModel physicsBodiesModel)
		{
			return null;
		}

		public INarrowPhaseCallback BuildNarrowPhaseCallback(PhysicsBodiesModel physicsBodiesModel)
		{
			return null;
		}
	}
}
