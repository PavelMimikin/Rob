using System.Collections.Generic;
using ClientCore.Models.VehiclesCollisionsModel;
using Framework.Ecs.System;
using Framework.Ecs.Tick;
using Models.Models.PhysicsBodies;
using Models.Models.PhysicsScene;
using Models.Physics.PhysicsBodies;

namespace ClientCore.Systems
{
	public class CollectVehiclesCollisionsSystem : System<PhysicsBodyId>
	{
		private readonly PhysicsSceneModel _physicsSceneModel;

		private readonly PhysicsBodiesModel _physicsBodiesModel;

		private readonly IVehiclesCollisionsModel _vehiclesCollisionsModel;

		private readonly List<int> _usedContacts;

		public CollectVehiclesCollisionsSystem(PhysicsSceneModel physicsSceneModel, PhysicsBodiesModel physicsBodiesModel, IVehiclesCollisionsModel vehiclesCollisionsModel)
			: base(0)
		{
		}

		protected override void Tick(ITick tick)
		{
		}
	}
}
