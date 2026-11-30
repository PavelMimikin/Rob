using System;
using System.Runtime.CompilerServices;
using Framework.Ecs.System;
using Framework.Ecs.Tick;
using Models.Models.TickDataModels.Helicopter;
using Models.Models.TickDataModels.Vehicle;
using Models.Models.TickDataModels.Vehicle.Wheel;

namespace Models.Systems
{
	[TupleElementNames(new string[] { "stateTickData", "sleepTickData", "wheels" })]
	public class HelicopterControllerStateSystem : System<ValueTuple<HelicopterStateTickDataModel, VehicleSleepTickDataModel, VehicleWheelGroundTickDataModel[]>>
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
}
