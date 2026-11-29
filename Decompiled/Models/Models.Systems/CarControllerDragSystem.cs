using Framework.Ecs.System;
using Framework.Ecs.Tick;
using Models.Models.CarPhysicsDragSettings;
using Models.Models.PhysicsScene;
using Models.Models.TickDataModels.Vehicle;
using Models.Models.TickDataModels.Vehicle.Wheel;
using Models.Physics.PhysicsBodies;

namespace Models.Systems;

public class CarControllerDragSystem : System<(PhysicsBodyId bodyId, CarPhysicsDragSettingsModel physicsDragSettings, VehicleSleepTickDataModel sleepTickData, VehicleWheelGroundTickDataModel[] wheels)>
{
	private readonly PhysicsSceneModel _physicsSceneModel;

	public CarControllerDragSystem(PhysicsSceneModel physicsSceneModel)
		: base(0)
	{
	}

	protected override void Tick(ITick tick)
	{
	}
}
