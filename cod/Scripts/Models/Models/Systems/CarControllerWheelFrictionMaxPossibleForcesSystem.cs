using System;
using System.Runtime.CompilerServices;
using Framework.Ecs.System;
using Framework.Ecs.Tick;
using Models.Models.PhysicsDebug.Models.PhysicsDebugEnabled;
using Models.Models.PhysicsDebug.Models.PhysicsDebugModel;
using Models.Models.TickDataModels.Car.Wheel;
using Models.Models.TickDataModels.Vehicle;
using Models.Models.TickDataModels.Vehicle.Wheel;

namespace Models.Systems
{
	[TupleElementNames(new string[] { "id", "sleepTickData", "wheels", null, null, null })]
	public class CarControllerWheelFrictionMaxPossibleForcesSystem : System<ValueTuple<int, VehicleSleepTickDataModel, ValueTuple<VehicleWheelGroundTickDataModel, VehicleWheelLoadTickDataModel, CarWheelFrictionTickDataModel>[]>>
	{
		private readonly PhysicsDebugEnabledModel _physicsDebugEnabledModel;

		private readonly IPhysicsDebugModel _physicsDebugModel;

		private readonly float _invDt;

		public CarControllerWheelFrictionMaxPossibleForcesSystem(float tickDeltaTime, PhysicsDebugEnabledModel physicsDebugEnabledModel, IPhysicsDebugModel physicsDebugModel)
			: base(0)
		{
		}

		protected override void Tick(ITick tick)
		{
		}
	}
}
