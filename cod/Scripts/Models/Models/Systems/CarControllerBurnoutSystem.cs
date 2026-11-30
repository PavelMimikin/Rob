using System;
using System.Runtime.CompilerServices;
using Framework.Ecs.System;
using Framework.Ecs.Tick;
using Models.Models.CarBurnoutInput;
using Models.Models.CarBurnoutSettings;
using Models.Models.CarSteering;
using Models.Models.CarSteeringSettings;
using Models.Models.PhysicsScene;
using Models.Models.PrimitiveModel;
using Models.Models.TickDataModels.Car;
using Models.Models.TickDataModels.Car.Wheel;
using Models.Models.TickDataModels.Vehicle;
using Models.Models.TickDataModels.Vehicle.Wheel;
using Models.Physics.PhysicsBodies;
using Models.Physics.RigidBodies.Data;
using Models.References.Car;

namespace Models.Systems
{
	[TupleElementNames(new string[]
	{
		"bodyId", "description", "burnoutSettings", "transformTickData", "sleepTickData", "burnoutTickData", "burnout", "burnoutInput", "steering", "steeringSettings",
		"wheels", "isPartialPrediction", null, null, null, null, null, null, null, null
	})]
	public class CarControllerBurnoutSystem : System<ValueTuple<PhysicsBodyId, CarDescription, CarBurnoutSettingsModel, VehicleTransformTickDataModel, VehicleSleepTickDataModel, CarBurnoutTickDataModel, IPrimitiveModel<bool>, ValueTuple<CarBurnoutInputModel, CarSteeringModel, CarSteeringSettingsModel, ValueTuple<VehicleWheelGroundTickDataModel, CarWheelBurnoutStateTickDataModel, VehicleWheelLinkTickDataModel>[], bool>>>
	{
		private readonly PhysicsSceneModel _physicsSceneModel;

		private readonly VehicleWheelGroundTickDataModel[] _wheelsGroundTickData;

		public CarControllerBurnoutSystem(PhysicsSceneModel physicsSceneModel)
			: base(0)
		{
		}

		protected override void Tick(ITick tick)
		{
		}

		private void EnableBurnoutState(IPrimitiveModel<bool> burnout, CarBurnoutTickDataModel burnoutTickData, bool isPartialPrediction, int rotationAxisWheelIndex, int rotationAxisPairWheelIndex)
		{
		}

		private void DisableBurnoutState(IPrimitiveModel<bool> burnout, CarBurnoutTickDataModel burnoutTickData, bool isPartialPrediction)
		{
		}

		private void SetBurnoutState(IPrimitiveModel<bool> burnout, CarBurnoutTickDataModel burnoutTickData, bool isPartialPrediction, bool value, int rotationAxisWheelIndex, int rotationAxisPairWheelIndex)
		{
		}

		private ReadOnlySpan<VehicleWheelGroundTickDataModel> GetWheelsGroundTickData(ValueTuple<VehicleWheelGroundTickDataModel, CarWheelBurnoutStateTickDataModel, VehicleWheelLinkTickDataModel>[] wheels)
		{
			//IL_0002: Unknown result type (might be due to invalid IL or missing references)
			//IL_0008: Unknown result type (might be due to invalid IL or missing references)
			return default(ReadOnlySpan<VehicleWheelGroundTickDataModel>);
		}

		private bool IsCarAvailableToBurnout(ref RigidBodyData body, CarBurnoutSettingsModel burnoutSettings, CarBurnoutTickDataModel burnoutTickData, ReadOnlySpan<VehicleWheelGroundTickDataModel> wheelsGroundTickData)
		{
			return false;
		}

		private bool IsCarVelocitiesAvailableToBurnout(ref RigidBodyData body, CarBurnoutSettingsModel burnoutSettings, CarBurnoutTickDataModel burnoutTickData)
		{
			return false;
		}

		private float GetCollisionMod(PhysicsBodyId bodyId, Span<float> bodyTransformMatrix, float steeringAngle, int rotationAxisWheelIndex)
		{
			return 0f;
		}
	}
}
