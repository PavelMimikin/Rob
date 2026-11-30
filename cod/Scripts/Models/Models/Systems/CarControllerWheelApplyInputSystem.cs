using System;
using System.Runtime.CompilerServices;
using Framework.Ecs.System;
using Framework.Ecs.Tick;
using Models.Models.CarDriveInput;
using Models.Models.CarHandBrakeInput;
using Models.Models.CarTransmission;
using Models.Models.CarTransmissionSettings;
using Models.Models.CarUpgradesSettings;
using Models.Models.CarUpgradesSlots;
using Models.Models.PhysicsDebug.Models.PhysicsDebugEnabled;
using Models.Models.PhysicsDebug.Models.PhysicsDebugModel;
using Models.Models.PhysicsScene;
using Models.Models.TickDataModels.Car;
using Models.Models.TickDataModels.Car.Wheel;
using Models.Models.TickDataModels.Vehicle;
using Models.Models.TickDataModels.Vehicle.Wheel;
using Models.Physics.PhysicsBodies;
using Models.References.Car;
using Models.References.Car.CarTypes;
using Models.References.Vehicle;

namespace Models.Systems
{
	[TupleElementNames(new string[]
	{
		"id", "bodyId", "driveInput", "handBrakeInput", "carDescription", "transmissionSettings", "transmission", "upgradesSettings", "upgradesSlots", "stateTickData",
		"burnoutTickData", "sleepTickData", "wheels", null, null, null, null, null, null, "wheelDescription",
		"wheelGroundTickData", "wheelFrictionTickData"
	})]
	public class CarControllerWheelApplyInputSystem : System<ValueTuple<int, PhysicsBodyId, CarDriveInputModel, CarHandBrakeInputModel, CarDescription, CarTransmissionSettingsModel, CarTransmissionModel, ValueTuple<CarUpgradesSettingsModel, CarUpgradesSlotsModel, CarStateTickDataModel, CarBurnoutTickDataModel, VehicleSleepTickDataModel, ValueTuple<VehicleWheelDescription, VehicleWheelGroundTickDataModel, CarWheelFrictionTickDataModel>[]>>>
	{
		private readonly PhysicsSceneModel _physicsSceneModel;

		private readonly float _tickDeltaTime;

		private readonly PhysicsDebugEnabledModel _physicsDebugEnabledModel;

		private readonly IPhysicsDebugModel _physicsDebugModel;

		private const float _brakeSignChangeEps = 0.01f;

		private const float _blockEps = 0.1f;

		public CarControllerWheelApplyInputSystem(PhysicsSceneModel physicsSceneModel, float tickDeltaTime, PhysicsDebugEnabledModel physicsDebugEnabledModel, IPhysicsDebugModel physicsDebugModel)
			: base(0)
		{
		}

		protected override void Tick(ITick tick)
		{
		}

		private float CalculateSignedAcceleration(CarStateTickDataModel carStateTickData, CarDriveInputModel driveInput, CarTransmissionSettingsModel transmissionSettings, CarTransmissionModel transmission, CarUpgradesSettingsModel upgradesSettings, CarUpgradesSlotsModel upgradesSlotsModel)
		{
			return 0f;
		}

		private float CalculateSignedBrake(CarDriveInputModel driveInput, CarTransmissionSettingsModel transmissionSettings)
		{
			return 0f;
		}

		private float CalculateAirResistanceAcceleration(PhysicsBodyId bodyId, CarDriveInputModel driveInput, CarStateTickDataModel carStateTickData, CarHandling handling, CarTransmissionModel transmission)
		{
			return 0f;
		}

		private float AddAcceleration(float oldFakeAngularLinearVelocity, float signedAcceleration)
		{
			return 0f;
		}

		private float AddBrake(float oldFakeAngularLinearVelocity, float signedBrake)
		{
			return 0f;
		}
	}
}
