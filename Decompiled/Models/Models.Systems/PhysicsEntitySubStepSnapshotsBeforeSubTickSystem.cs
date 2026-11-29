using Framework.Ecs.System;
using Framework.Ecs.Tick;
using Models.Models.PhysicsEntitySubStepSnapshots;
using Models.Models.PhysicsScene;
using Models.Physics.PhysicsBodies;

namespace Models.Systems;

public class PhysicsEntitySubStepSnapshotsBeforeSubTickSystem : System<(PhysicsBodyId bodyId, PhysicsEntitySubStepSnapshotsModel subStepSnapshots)>
{
	private readonly PhysicsSceneModel _physicsSceneModel;

	public PhysicsEntitySubStepSnapshotsBeforeSubTickSystem(PhysicsSceneModel physicsSceneModel)
		: base(0)
	{
	}

	protected override void Tick(ITick tick)
	{
	}
}
