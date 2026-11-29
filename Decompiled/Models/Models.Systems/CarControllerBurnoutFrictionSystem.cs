using Framework.Ecs.System;
using Framework.Ecs.Tick;
using Models.Models.CarBurnoutSettings;
using Models.Models.TickDataModels.Car.Wheel;
using Models.Models.TickDataModels.Vehicle;
using Models.Models.TickDataModels.Vehicle.Wheel;

namespace Models.Systems;

public class CarControllerBurnoutFrictionSystem : System<(CarBurnoutSettingsModel burnoutSettings, VehicleSleepTickDataModel sleepTickData, (CarWheelFrictionTickDataModel wheelFrictionTickData, VehicleWheelGroundTickDataModel wheelGroundTickData, VehicleWheelLoadTickDataModel wheelLoadTickData, CarWheelBurnoutStateTickDataModel wheelBurnoutStateTickData)[] wheels)>
{
	protected override void Tick(ITick tick)
	{
	}

	public CarControllerBurnoutFrictionSystem()
		: base(0)
	{
	}
}
