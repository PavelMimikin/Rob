using ClientCore.Models.VehiclesCollisionsModel;
using Framework.Ecs.System;
using Framework.Ecs.Tick;
using Models.Models.PhysicsBodies;
using Models.Models.PhysicsScene;
using Models.Physics.PhysicsBodies;

namespace ClientCore.Systems
{
	public class CollectVehicleCollisionsWithBreakableCollidersSystem : System<PhysicsBodyId>
	{
		private readonly PhysicsSceneModel _physicsSceneModel;

		private readonly PhysicsBodiesModel _physicsBodiesModel;

		private readonly IVehicleCollisionsWithBreakableCollidersModel _vehicleCollisionsWithBreakableCollidersModel;

		public CollectVehicleCollisionsWithBreakableCollidersSystem(PhysicsSceneModel physicsSceneModel, PhysicsBodiesModel physicsBodiesModel, IVehicleCollisionsWithBreakableCollidersModel vehicleCollisionsWithBreakableCollidersModel)
			: base(0)
		{
		}

		protected override void Tick(ITick tick)
		{
		}
	}
}
