using System;
using System.Runtime.CompilerServices;
using Framework.Ecs.System;
using Framework.Ecs.Tick;
using Models.Models.PhysicsScene;
using Models.Models.VehicleSleep;
using Models.Physics.PhysicsBodies;

namespace Models.Systems
{
	[TupleElementNames(new string[] { "bodyId", "sleep" })]
	public class UpdateVehicleSleepFromPhysicsSceneSystem : System<ValueTuple<PhysicsBodyId, VehicleSleepModel>>
	{
		private readonly PhysicsSceneModel _physicsSceneModel;

		public UpdateVehicleSleepFromPhysicsSceneSystem(PhysicsSceneModel physicsSceneModel)
			: base(0)
		{
		}

		protected override void Tick(ITick tick)
		{
		}
	}
}
