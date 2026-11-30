using System;
using System.Runtime.CompilerServices;
using Framework.Ecs.System;
using Framework.Ecs.Tick;
using Models.Models.PhysicsScene;
using Models.Models.TickDataModels.Vehicle;
using Models.Models.TickDataModels.Vehicle.Wheel;

namespace Models.Systems
{
	[TupleElementNames(new string[] { "sleepTickData", "wheels" })]
	public class VehicleControllerSuspensionLimitClearConstraintSystem : System<ValueTuple<VehicleSleepTickDataModel, VehicleWheelSuspensionLimitTickDataModel[]>>
	{
		private readonly PhysicsSceneModel _physicsSceneModel;

		public VehicleControllerSuspensionLimitClearConstraintSystem(PhysicsSceneModel physicsSceneModel)
			: base(0)
		{
		}

		protected override void Tick(ITick tick)
		{
		}
	}
}
