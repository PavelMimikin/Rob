using System;
using System.Runtime.CompilerServices;
using Framework.Ecs.System;
using Framework.Ecs.Tick;
using Models.Models.DoorPhysics;
using Models.Models.DoorState;
using Models.Models.EventModel;
using Models.Models.PhysicsScene;

namespace Models.Systems
{
	[TupleElementNames(new string[] { "doorStateModel", "doorPhysicsModel", "stateChangedEvent" })]
	public class DoorPhysicsStateSystem : System<ValueTuple<DoorStateModel, DoorPhysicsModel, IEventModel>>
	{
		private readonly PhysicsSceneModel _physicsSceneModel;

		public DoorPhysicsStateSystem(PhysicsSceneModel physicsSceneModel)
			: base(0)
		{
		}

		protected override void Tick(ITick tick)
		{
		}
	}
}
