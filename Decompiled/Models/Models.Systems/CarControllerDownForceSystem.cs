using Framework.Ecs.System;
using Framework.Ecs.Tick;
using Models.Models.PhysicsScene;
using Models.Models.TickDataModels.Vehicle;
using Models.Physics.PhysicsBodies;
using Models.References.Car;

namespace Models.Systems;

public class CarControllerDownForceSystem : System<(PhysicsBodyId bodyId, CarDescription carDescription, VehicleTransformTickDataModel transformTickData, VehicleSleepTickDataModel sleepTickData)>
{
	private readonly PhysicsSceneModel _physicsSceneModel;

	public CarControllerDownForceSystem(PhysicsSceneModel physicsSceneModel)
		: base(0)
	{
	}

	protected override void Tick(ITick tick)
	{
	}
}
