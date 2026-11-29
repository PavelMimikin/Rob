using Framework.Ecs.System;
using Framework.Ecs.Tick;
using Models.Models.PhysicsScene;
using Models.Models.TickDataModels.Vehicle;
using Models.Models.TickDataModels.Vehicle.Wheel;

namespace Models.Systems;

public class VehicleControllerSuspensionLimitClearConstraintSystem : System<(VehicleSleepTickDataModel sleepTickData, VehicleWheelSuspensionLimitTickDataModel[] wheels)>
{
	private readonly PhysicsSceneModel _physicsSceneModel;

	public VehicleControllerSuspensionLimitClearConstraintSystem(PhysicsSceneModel physicsSceneModel)
		: base(0)
	{
	}

	protected override void Tick(ITick tick)
	{
	}
}
