using System;
using System.Runtime.CompilerServices;
using Framework.Ecs.System;
using Framework.Ecs.Tick;
using Models.Models.PhysicsScene;
using Models.Models.TickDataModels.Vehicle;
using Models.Physics.PhysicsBodies;
using Models.References.Car;

namespace Models.Systems
{
	[TupleElementNames(new string[] { "bodyId", "carDescription", "transformTickData", "sleepTickData" })]
	public class CarControllerDownForceSystem : System<ValueTuple<PhysicsBodyId, CarDescription, VehicleTransformTickDataModel, VehicleSleepTickDataModel>>
	{
		private readonly PhysicsSceneModel _physicsSceneModel;

		public CarControllerDownForceSystem(PhysicsSceneModel physicsSceneModel)
			: base(0)
		{
		}

		protected override void Tick(ITick tick)
		{
		}
	}
}
