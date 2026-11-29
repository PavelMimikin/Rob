using Framework.Ecs.System;
using Framework.Ecs.Tick;
using Models.Models.TickDataModels.Car.Wheel;
using Models.Models.TickDataModels.Vehicle;
using Models.Models.TickDataModels.Vehicle.Wheel;

namespace Models.Systems;

public class CarControllerCombinedFrictionSystem : System<(VehicleSleepTickDataModel sleepTickData, (CarWheelFrictionTickDataModel wheelFrictionTickData, VehicleWheelGroundTickDataModel wheelGroundTickData, VehicleWheelLoadTickDataModel wheelLoadTickData)[] wheels)>
{
	protected override void Tick(ITick tick)
	{
	}

	private (float, float) CalculateLongitudinalFrictionForce(VehicleWheelGroundTickDataModel wheelGroundTickData, VehicleWheelLoadTickDataModel wheelLoadTickData, CarWheelFrictionTickDataModel wheelFrictionTickData)
	{
		return default;
	}

	private (float, float) CalculateLateralFrictionForce(VehicleWheelGroundTickDataModel wheelGroundTickData, VehicleWheelLoadTickDataModel wheelLoadTickData, CarWheelFrictionTickDataModel wheelFrictionTickData)
	{
		return default;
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
