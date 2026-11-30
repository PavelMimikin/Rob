using Models.Models.PhysicsBodies;
using Models.Physics.BroadPhase.BroadPhaseCallbacks;
using Models.Physics.NarrowPhase.NarrowPhaseCallbacks;

namespace Models.Physics.Rules
{
	public interface IPhysicsRules
	{
		IBroadPhaseCallback BuildBroadPhaseCallback(PhysicsBodiesModel physicsBodiesModel);

		INarrowPhaseCallback BuildNarrowPhaseCallback(PhysicsBodiesModel physicsBodiesModel);
	}
}
