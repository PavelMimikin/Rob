using System;
using System.Runtime.CompilerServices;
using Framework.Ecs.System;
using Framework.Ecs.Tick;
using Models.Models.CarBurnoutInput;
using Models.Models.CarDriveInput;
using Models.Models.CarHandBrakeInput;
using Models.Models.CarSteeringInput;

namespace Models.Systems
{
	[TupleElementNames(new string[] { "driveInput", "steeringInput", "handBrakeInput", "burnoutInput" })]
	public class CarControllerClearInputSystem : System<ValueTuple<CarDriveInputModel, CarSteeringInputModel, CarHandBrakeInputModel, CarBurnoutInputModel>>
	{
		protected override void Tick(ITick tick)
		{
		}

		public CarControllerClearInputSystem()
			: base(0)
		{
		}
	}
}
