using System;
using System.Runtime.CompilerServices;
using Framework.Ecs.System;
using Framework.Ecs.Tick;
using Models.Models.HelicopterChassisSettings;
using Models.Models.PhysicsScene;
using Models.Models.TickDataModels.Helicopter.Wheel;
using Models.Models.TickDataModels.Vehicle;
using Models.Models.TickDataModels.Vehicle.Wheel;
using Models.Physics.PhysicsBodies;
using Models.References.Helicopter;

namespace Models.Systems
{
	[TupleElementNames(new string[]
	{
		"bodyId", "transformTickData", "linksTickData", "description", "chassisSettings", "sleepTickData", "wheels", "suspension", "link", "ground",
		"friction", "load"
	})]
	public class HelicopterControllerChassisSystem : System<ValueTuple<PhysicsBodyId, VehicleTransformTickDataModel, VehicleLinksTickDataModel, HelicopterDescription, HelicopterChassisSettingsModel, VehicleSleepTickDataModel, ValueTuple<VehicleWheelSuspensionTickDataModel, VehicleWheelLinkTickDataModel, VehicleWheelGroundTickDataModel, HelicopterWheelFrictionTickDataModel, VehicleWheelLoadTickDataModel>[]>>
	{
		private readonly PhysicsSceneModel _physicsSceneModel;

		private readonly float _invDt;

		private readonly float[] _floatData;

		public HelicopterControllerChassisSystem(PhysicsSceneModel physicsSceneModel, float tickDeltaTime)
			: base(0)
		{
		}

		protected override void Tick(ITick tick)
		{
		}

		private bool IsAtLeastOneWheelTouchGround(ValueTuple<VehicleWheelSuspensionTickDataModel, VehicleWheelLinkTickDataModel, VehicleWheelGroundTickDataModel, HelicopterWheelFrictionTickDataModel, VehicleWheelLoadTickDataModel>[] wheels)
		{
			return false;
		}

		private void CalculateGroundSurface(Span<float> transformMatrix, ValueTuple<VehicleWheelSuspensionTickDataModel, VehicleWheelLinkTickDataModel, VehicleWheelGroundTickDataModel, HelicopterWheelFrictionTickDataModel, VehicleWheelLoadTickDataModel>[] wheels)
		{
		}

		private void CalculateFrictionForces(PhysicsBodyId bodyId, Span<float> transformMatrix, VehicleLinksTickDataModel linksTickData, HelicopterDescription description, HelicopterChassisSettingsModel chassisSettings, ValueTuple<VehicleWheelSuspensionTickDataModel, VehicleWheelLinkTickDataModel, VehicleWheelGroundTickDataModel, HelicopterWheelFrictionTickDataModel, VehicleWheelLoadTickDataModel>[] wheels)
		{
		}

		private void ApplyFrictionForces(PhysicsBodyId bodyId, ValueTuple<VehicleWheelSuspensionTickDataModel, VehicleWheelLinkTickDataModel, VehicleWheelGroundTickDataModel, HelicopterWheelFrictionTickDataModel, VehicleWheelLoadTickDataModel>[] wheels)
		{
		}
	}
}
