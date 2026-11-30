using System;
using System.Runtime.CompilerServices;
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

namespace Models.Systems
{
	[TupleElementNames(new string[]
	{
		"bodyId", "suspensionSettings", "description", "tireFrictionSettings", "upgradesSettings", "upgradesSlots", "transformTickData", "linksTickData", "sleepTickData", "wheels",
		null, null, null, "wheelDescription", "wheelGroundTickData", "wheelLoadTickData", "wheelLinkTickData", "wheelSuspensionLimitTickData", "wheelFrictionTickData"
	})]
	public class CarControllerPreparePhysicsForTickSystem : System<ValueTuple<PhysicsBodyId, VehicleSuspensionSettingsModel, CarDescription, CarTireFrictionSettingsModel, CarUpgradesSettingsModel, CarUpgradesSlotsModel, VehicleTransformTickDataModel, ValueTuple<VehicleLinksTickDataModel, VehicleSleepTickDataModel, ValueTuple<VehicleWheelDescription, VehicleWheelGroundTickDataModel, VehicleWheelLoadTickDataModel, VehicleWheelLinkTickDataModel, VehicleWheelSuspensionLimitTickDataModel, CarWheelFrictionTickDataModel>[]>>>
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
}
