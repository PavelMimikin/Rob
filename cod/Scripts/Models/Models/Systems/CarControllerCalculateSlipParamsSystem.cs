using System;
using System.Runtime.CompilerServices;
using Framework.Ecs.System;
using Framework.Ecs.Tick;
using Models.Models.CarTireFrictionSettings;
using Models.Models.PhysicsDebug.Data.Car;
using Models.Models.PhysicsDebug.Models.PhysicsDebugEnabled;
using Models.Models.PhysicsDebug.Models.PhysicsDebugModel;
using Models.Models.TickDataModels.Car;
using Models.Models.TickDataModels.Car.Wheel;
using Models.Models.TickDataModels.Vehicle;
using Models.Models.TickDataModels.Vehicle.Wheel;
using Models.Models.VehicleWheelSlipAngle;
using Models.Models.VehicleWheelSlipRatio;

namespace Models.Systems
{
	[TupleElementNames(new string[] { "id", "tireFrictionSettings", "sleepTickData", "burnoutTickData", "wheels", "isPartialPrediction", "wheelGroundTickData", "wheelFrictionTickData", "wheelSlipRatioModel", "wheelSlipAngleModel" })]
	public class CarControllerCalculateSlipParamsSystem : System<ValueTuple<int, CarTireFrictionSettingsModel, VehicleSleepTickDataModel, CarBurnoutTickDataModel, ValueTuple<VehicleWheelGroundTickDataModel, CarWheelFrictionTickDataModel, VehicleWheelSlipRatioModel, VehicleWheelSlipAngleModel>[], bool>>
	{
		private readonly PhysicsDebugEnabledModel _physicsDebugEnabledModel;

		private readonly IPhysicsDebugModel _physicsDebugModel;

		public CarControllerCalculateSlipParamsSystem(PhysicsDebugEnabledModel physicsDebugEnabledModel, IPhysicsDebugModel physicsDebugModel)
			: base(0)
		{
		}

		protected override void Tick(ITick tick)
		{
		}

		private void CalculateDefaultSlipRatio(int wheelIndex, CarWheelFrictionTickDataModel wheelFrictionTickData, CarTireFrictionSettingsModel tireFrictionSettings, PhysicsDebugCarWheelTickData physicsDebugWheel, CarBurnoutTickDataModel burnoutTickData, out float slipRatio, out int slipRatioSign)
		{
			slipRatio = default(float);
			slipRatioSign = default(int);
		}

		private void CalculateDefaultSlipAngle(CarWheelFrictionTickDataModel wheelFrictionTickData, out float slipAngle, out int slipAngleSign)
		{
			slipAngle = default(float);
			slipAngleSign = default(int);
		}

		private void CalculateSleepingSlipRatio(int wheelIndex, CarTireFrictionSettingsModel tireFrictionSettings, PhysicsDebugCarWheelTickData physicsDebugWheel, CarBurnoutTickDataModel burnoutTickData, out float slipRatio, out int slipRatioSign)
		{
			slipRatio = default(float);
			slipRatioSign = default(int);
		}

		private void CalculateSleepingSlipAngle(out float slipAngle, out int slipAngleSign)
		{
			slipAngle = default(float);
			slipAngleSign = default(int);
		}

		private void CalculateAirSlipRatio(PhysicsDebugCarWheelTickData physicsDebugWheel, out float slipRatio, out int slipRatioSign)
		{
			slipRatio = default(float);
			slipRatioSign = default(int);
		}

		private void CalculateAirSlipAngle(out float slipAngle, out int slipAngleSign)
		{
			slipAngle = default(float);
			slipAngleSign = default(int);
		}
	}
}
