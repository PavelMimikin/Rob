using Framework.Ecs.System;
using Framework.Ecs.Tick;
using Models.Models.CarTireFrictionSettings;
using Models.Models.PhysicsScene;
using Models.Models.TickDataModels.Car.Wheel;
using Models.Models.TickDataModels.Vehicle;
using Models.Models.TickDataModels.Vehicle.Wheel;
using Models.Physics.PhysicsBodies;

namespace Models.Systems;

public class CarControllerApplyFrictionSystem : System<(PhysicsBodyId bodyId, CarTireFrictionSettingsModel tireFrictionSettings, VehicleLinksTickDataModel linksTickData, VehicleSleepTickDataModel sleepTickData, (VehicleWheelGroundTickDataModel wheelGroundTickData, VehicleWheelLinkTickDataModel wheelLinkTickData, CarWheelFrictionTickDataModel wheelFrictionTickData)[] wheels)>
{
	private readonly PhysicsSceneModel _physicsSceneModel;

	public CarControllerApplyFrictionSystem(PhysicsSceneModel physicsSceneModel)
		: base(0)
	{
	}

	protected override void Tick(ITick tick)
	{
	}
}
