using System;
using System.Runtime.CompilerServices;
using Framework.Ecs.System;
using Framework.Ecs.Tick;
using Models.Models.TickDataModels.Car.Wheel;
using Models.Models.TickDataModels.Vehicle;
using Models.Models.TickDataModels.Vehicle.Wheel;

namespace Models.Systems
{
	[TupleElementNames(new string[] { "sleepTickData", "wheels", "wheelFrictionTickData", "wheelGroundTickData", "wheelLoadTickData" })]
	public class CarControllerCombinedFrictionSystem : System<ValueTuple<VehicleSleepTickDataModel, ValueTuple<CarWheelFrictionTickDataModel, VehicleWheelGroundTickDataModel, VehicleWheelLoadTickDataModel>[]>>
	{
		protected override void Tick(ITick tick)
		{
		}

		private ValueTuple<float, float> CalculateLongitudinalFrictionForce(VehicleWheelGroundTickDataModel wheelGroundTickData, VehicleWheelLoadTickDataModel wheelLoadTickData, CarWheelFrictionTickDataModel wheelFrictionTickData)
		{
			return default(ValueTuple<float, float>);
		}

		private ValueTuple<float, float> CalculateLateralFrictionForce(VehicleWheelGroundTickDataModel wheelGroundTickData, VehicleWheelLoadTickDataModel wheelLoadTickData, CarWheelFrictionTickDataModel wheelFrictionTickData)
		{
			return default(ValueTuple<float, float>);
		}

		private float ClampForce(float force, float maxForce)
		{
			return 0f;
		}

		public CarControllerCombinedFrictionSystem()
			: base(0)
		{
		}
	}
}
