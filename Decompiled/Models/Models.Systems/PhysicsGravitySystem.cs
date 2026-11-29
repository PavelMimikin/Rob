using System.Numerics;
using Framework.Ecs.System;
using Framework.Ecs.Tick;
using Models.Models.PhysicsScene;
using Models.Models.TickDataModels.Vehicle;
using Models.Physics.PhysicsBodies;

namespace Models.Systems;

public class PhysicsGravitySystem : System<(PhysicsBodyId bodyId, Vector3 gravityForce, VehicleSleepTickDataModel sleepTickData)>
{
	private readonly PhysicsSceneModel _physicsSceneModel;

	public PhysicsGravitySystem(PhysicsSceneModel physicsSceneModel)
		: base(0)
	{
	}

	protected override void Tick(ITick tick)
	{
	}
}
