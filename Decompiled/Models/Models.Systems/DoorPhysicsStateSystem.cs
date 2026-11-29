using Framework.Ecs.System;
using Framework.Ecs.Tick;
using Models.Models.DoorPhysics;
using Models.Models.DoorState;
using Models.Models.EventModel;
using Models.Models.PhysicsScene;

namespace Models.Systems;

public class DoorPhysicsStateSystem : System<(DoorStateModel doorStateModel, DoorPhysicsModel doorPhysicsModel, IEventModel stateChangedEvent)>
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
