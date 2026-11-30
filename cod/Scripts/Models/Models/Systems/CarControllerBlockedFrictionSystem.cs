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
	public class CarControllerBlockedFrictionSystem : System<ValueTuple<VehicleSleepTickDataModel, ValueTuple<CarWheelFrictionTickDataModel, VehicleWheelGroundTickDataModel, VehicleWheelLoadTickDataModel>[]>>
	{
		protected override void Tick(ITick tick)
		{
		}

		public CarControllerBlockedFrictionSystem()
			: base(0)
		{
		}
	}
}
