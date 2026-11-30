using System;
using System.Runtime.CompilerServices;
using Framework.Ecs.System;
using Framework.Ecs.Tick;
using Models.Models.CarParking;
using Models.Models.EventModel;
using Models.Models.PhysicsScene;
using Models.Models.TickDataModels.Car;
using Models.Models.VehicleSeats;
using Models.Models.Velocity;
using Models.Physics.PhysicsBodies;
using Models.References.Car;

namespace Models.Systems
{
	[TupleElementNames(new string[] { "bodyId", "carDescription", "carParking", "carParkingEvent", "seats", "linearVelocityModel", "stateTickData", "isPartialPrediction", null })]
	public class CarParkingSystem : System<ValueTuple<PhysicsBodyId, CarDescription, CarParkingModel, IEventModel, VehicleSeatsModel, VelocityModel, CarStateTickDataModel, ValueTuple<bool>>>
	{
		private readonly PhysicsSceneModel _physicsSceneModel;

		public CarParkingSystem(PhysicsSceneModel physicsSceneModel)
			: base(0)
		{
		}

		protected override void Tick(ITick tick)
		{
		}
	}
}
