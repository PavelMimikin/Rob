using System;
using System.Runtime.CompilerServices;
using Framework.Ecs.System;
using Framework.Ecs.Tick;
using Models.Models.CarBurnoutSettings;
using Models.Models.TickDataModels.Car.Wheel;
using Models.Models.TickDataModels.Vehicle;
using Models.Models.TickDataModels.Vehicle.Wheel;

namespace Models.Systems
{
	[TupleElementNames(new string[] { "burnoutSettings", "sleepTickData", "wheels", "wheelFrictionTickData", "wheelGroundTickData", "wheelLoadTickData", "wheelBurnoutStateTickData" })]
	public class CarControllerBurnoutFrictionSystem : System<ValueTuple<CarBurnoutSettingsModel, VehicleSleepTickDataModel, ValueTuple<CarWheelFrictionTickDataModel, VehicleWheelGroundTickDataModel, VehicleWheelLoadTickDataModel, CarWheelBurnoutStateTickDataModel>[]>>
	{
		protected override void Tick(ITick tick)
		{
		}

		public CarControllerBurnoutFrictionSystem()
			: base(0)
		{
		}
	}
}
