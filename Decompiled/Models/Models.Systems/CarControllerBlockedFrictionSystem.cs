using Framework.Ecs.System;
using Framework.Ecs.Tick;
using Models.Models.TickDataModels.Car.Wheel;
using Models.Models.TickDataModels.Vehicle;
using Models.Models.TickDataModels.Vehicle.Wheel;

namespace Models.Systems;

public class CarControllerBlockedFrictionSystem : System<(VehicleSleepTickDataModel sleepTickData, (CarWheelFrictionTickDataModel wheelFrictionTickData, VehicleWheelGroundTickDataModel wheelGroundTickData, VehicleWheelLoadTickDataModel wheelLoadTickData)[] wheels)>
{
	protected override void Tick(ITick tick)
	{
	}

	public CarControllerBlockedFrictionSystem()
		: base(0)
	{
	}
}
