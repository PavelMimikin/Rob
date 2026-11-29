using Framework.Ecs.System;
using Framework.Ecs.Tick;
using Models.Models.PhysicsScene;
using Models.Models.Velocity;
using Models.Physics.PhysicsBodies;

namespace Models.Systems;

public class UpdateVehicleVelocitiesFromPhysicsSceneSystem : System<(PhysicsBodyId bodyId, VelocityModel linearVelocityModel, VelocityModel angularVelocityModel)>
{
	private readonly PhysicsSceneModel _physicsSceneModel;

	private readonly float _eps;

	public UpdateVehicleVelocitiesFromPhysicsSceneSystem(PhysicsSceneModel physicsSceneModel, float eps)
		: base(0)
	{
	}

	protected override void Tick(ITick tick)
	{
	}
}
