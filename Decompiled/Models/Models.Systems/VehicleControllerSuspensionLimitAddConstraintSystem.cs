using Framework.Ecs.System;
using Framework.Ecs.Tick;
using Models.Models.PhysicsScene;
using Models.Models.TickDataModels.Vehicle;
using Models.Models.TickDataModels.Vehicle.Wheel;
using Models.Models.VehicleSuspensionSettings;
using Models.Physics.PhysicsBodies;

namespace Models.Systems;

public class VehicleControllerSuspensionLimitAddConstraintSystem : System<(PhysicsBodyId bodyId, VehicleSuspensionSettingsModel suspensionSettings, VehicleTransformTickDataModel transformTickData, VehicleLinksTickDataModel linksTickData, VehicleSleepTickDataModel sleepTickData, (VehicleWheelGroundTickDataModel groundTickData, VehicleWheelLinkTickDataModel linkTickData, VehicleWheelSuspensionLimitTickDataModel suspensionLimitTickData)[] wheels)>
{
	private readonly PhysicsSceneModel _physicsSceneModel;

	public VehicleControllerSuspensionLimitAddConstraintSystem(PhysicsSceneModel physicsSceneModel)
		: base(0)
	{
	}

	protected override void Tick(ITick tick)
	{
	}
}
