using Framework.Ecs.System;
using Framework.Ecs.Tick;
using Models.Models.PhysicsScene;
using Models.Models.TickDataModels.Vehicle;
using Models.Physics.PhysicsBodies;

namespace Models.Systems;

public class VehicleControllerDrownedPhysicsDragSystem : System<(PhysicsBodyId bodyId, VehicleWaterTickDataModel waterTickData, VehicleSleepTickDataModel sleepTickData)>
{
	private readonly PhysicsSceneModel _physicsSceneModel;

	public VehicleControllerDrownedPhysicsDragSystem(PhysicsSceneModel physicsSceneModel)
		: base(0)
	{
	}

	protected override void Tick(ITick tick)
	{
	}
}
