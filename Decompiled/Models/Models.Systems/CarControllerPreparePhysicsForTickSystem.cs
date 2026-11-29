using System;
using Framework.Ecs.System;
using Framework.Ecs.Tick;
using Models.Models.CarTireFrictionSettings;
using Models.Models.CarUpgradesSettings;
using Models.Models.CarUpgradesSlots;
using Models.Models.PhysicsScene;
using Models.Models.TickDataModels.Car.Wheel;
using Models.Models.TickDataModels.Vehicle;
using Models.Models.TickDataModels.Vehicle.Wheel;
using Models.Models.VehicleSuspensionSettings;
using Models.Physics.PhysicsBodies;
using Models.References.Car;
using Models.References.Vehicle;

namespace Models.Systems;

public class CarControllerPreparePhysicsForTickSystem : System<(PhysicsBodyId bodyId, VehicleSuspensionSettingsModel suspensionSettings, CarDescription description, CarTireFrictionSettingsModel tireFrictionSettings, CarUpgradesSettingsModel upgradesSettings, CarUpgradesSlotsModel upgradesSlots, VehicleTransformTickDataModel transformTickData, VehicleLinksTickDataModel linksTickData, VehicleSleepTickDataModel sleepTickData, (VehicleWheelDescription wheelDescription, VehicleWheelGroundTickDataModel wheelGroundTickData, VehicleWheelLoadTickDataModel wheelLoadTickData, VehicleWheelLinkTickDataModel wheelLinkTickData, VehicleWheelSuspensionLimitTickDataModel wheelSuspensionLimitTickData, CarWheelFrictionTickDataModel wheelFrictionTickData)[] wheels)>
{
	private readonly PhysicsSceneModel _physicsSceneModel;

	public CarControllerPreparePhysicsForTickSystem(PhysicsSceneModel physicsSceneModel)
		: base(0)
	{
	}

	protected override void Tick(ITick tick)
	{
	}

	private float CalculateGroundSearchCastLength(VehicleSuspensionSettingsModel suspensionSettings)
	{
		return 0f;
	}

	private void CalculateLinksDirection(Span<float> transformMatrix, VehicleLinksTickDataModel linksTickData)
	{
	}

	private void SetWheelParams(VehicleWheelDescription wheelDescription, CarDescription description, CarTireFrictionSettingsModel tireFrictionSettings, CarUpgradesSettingsModel upgradesSettings, CarUpgradesSlotsModel upgradesSlots, VehicleWheelLoadTickDataModel wheelLoadTickData, VehicleWheelSuspensionLimitTickDataModel wheelSuspensionLimitTickData, VehicleWheelGroundTickDataModel wheelGroundTickData, CarWheelFrictionTickDataModel wheelFrictionTickData)
	{
	}

	private void CalculateWheelLink(VehicleWheelDescription wheelDescription, Span<float> transformMatrix, VehicleWheelLinkTickDataModel wheelLinkTickData)
	{
	}

	private void CalculateWheelsBoundingBoxAABB(VehicleLinksTickDataModel vehicleLinksTickData, Span<float> transformMatrix, CarDescription description, float groundSearchCastLength)
	{
	}
}
