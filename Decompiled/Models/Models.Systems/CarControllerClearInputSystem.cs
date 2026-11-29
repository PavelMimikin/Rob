using Framework.Ecs.System;
using Framework.Ecs.Tick;
using Models.Models.CarBurnoutInput;
using Models.Models.CarDriveInput;
using Models.Models.CarHandBrakeInput;
using Models.Models.CarSteeringInput;

namespace Models.Systems;

public class CarControllerClearInputSystem : System<(CarDriveInputModel driveInput, CarSteeringInputModel steeringInput, CarHandBrakeInputModel handBrakeInput, CarBurnoutInputModel burnoutInput)>
{
	protected override void Tick(ITick tick)
	{
	}

	public CarControllerClearInputSystem()
		: base(0)
	{
	}
}
