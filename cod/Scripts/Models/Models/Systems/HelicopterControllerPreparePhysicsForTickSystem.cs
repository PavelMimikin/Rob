using System;
using System.Runtime.CompilerServices;
using Framework.Ecs.System;
using Framework.Ecs.Tick;
using Models.Models.HelicopterWheel;
using Models.Models.PhysicsScene;
using Models.Models.TickDataModels.Vehicle;
using Models.Models.TickDataModels.Vehicle.Wheel;
using Models.Models.VehicleSuspensionSettings;
using Models.Physics.PhysicsBodies;
using Models.References.Helicopter;

namespace Models.Systems
{
	[TupleElementNames(new string[]
	{
		"bodyId", "suspensionSettings", "description", "transformTickData", "linksTickData", "sleepTickData", "wheels", "wheel", "wheelGroundTickData", "wheelLinkTickData",
		"wheelSuspensionLimitTickData", "wheelLoadTickData"
	})]
	public class HelicopterControllerPreparePhysicsForTickSystem : System<ValueTuple<PhysicsBodyId, VehicleSuspensionSettingsModel, HelicopterDescription, VehicleTransformTickDataModel, VehicleLinksTickDataModel, VehicleSleepTickDataModel, ValueTuple<HelicopterWheelModel, VehicleWheelGroundTickDataModel, VehicleWheelLinkTickDataModel, VehicleWheelSuspensionLimitTickDataModel, VehicleWheelLoadTickDataModel>[]>>
	{
		private readonly PhysicsSceneModel _physicsSceneModel;

		public HelicopterControllerPreparePhysicsForTickSystem(PhysicsSceneModel physicsSceneModel)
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

		private void CalculateLinksDirection(Span<float> transformMatrix, VehicleLinksTickDataModel vehicleLinksTickData)
		{
		}

		private void SetWheelParams(HelicopterWheelModel wheel, HelicopterDescription description, VehicleWheelSuspensionLimitTickDataModel wheelSuspensionLimitTickData, VehicleWheelGroundTickDataModel wheelGroundTickData, VehicleWheelLoadTickDataModel wheelLoadTickData)
		{
		}

		private void CalculateWheelLink(HelicopterWheelModel wheel, Span<float> transformMatrix, VehicleWheelLinkTickDataModel wheelLinkTickData)
		{
		}

		private void CalculateWheelsBoundingBoxAABB(VehicleLinksTickDataModel vehicleLinksTickData, Span<float> transformMatrix, HelicopterDescription description, float groundSearchCastLength)
		{
		}
	}
}
