using Framework.Ecs.System;
using Framework.Ecs.Tick;
using Models.Models.PhysicsScene;
using Models.Models.RigidBodyEnabledModel;
using Models.Physics.PhysicsBodies;

namespace Models.Systems;

public class UpdateRigidBodyEnabledSystem : System<(PhysicsBodyId bodyId, IRigidBodyEnabledModel rigidBodyEnabledModel)>
{
	private readonly PhysicsSceneModel _physicsSceneModel;

	public UpdateRigidBodyEnabledSystem(PhysicsSceneModel physicsSceneModel)
		: base(0)
	{
	}

	protected override void Tick(ITick tick)
	{
	}
}
