using Framework.Ecs.System;
using Framework.Ecs.Tick;
using Models.Models.TickDataModels.Helicopter;
using Models.Models.TickDataModels.Vehicle;
using Models.Models.TickDataModels.Vehicle.Wheel;

namespace Models.Systems;

public class HelicopterControllerStateSystem : System<(HelicopterStateTickDataModel stateTickData, VehicleSleepTickDataModel sleepTickData, VehicleWheelGroundTickDataModel[] wheels)>
{
	protected override void Tick(ITick tick)
	{
	}

	private HelicopterHandlingState CalculateHandlingState(int touchGroundWheelsCount)
	{
		return HelicopterHandlingState.Grounded;
	}

	private int GetWheelsTouchGroundCount(VehicleWheelGroundTickDataModel[] wheels)
	{
		return 0;
	}

	public HelicopterControllerStateSystem()
		: base(0)
	{
	}
}
