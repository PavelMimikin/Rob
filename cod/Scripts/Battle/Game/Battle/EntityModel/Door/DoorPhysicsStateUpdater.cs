using Core.Updater;
using Models.Models.Door;
using Models.Models.PhysicsScene;
using Models.References.Door;

namespace Game.Battle.EntityModel.Door
{
	public class DoorPhysicsStateUpdater : IUpdater
	{
		private readonly DoorModel _serverModel;

		private readonly PhysicsSceneModel _physicsSceneModel;

		private DoorStateDescription _lastState;

		public DoorPhysicsStateUpdater(DoorModel serverModel, PhysicsSceneModel physicsSceneModel)
		{
		}

		public void Update()
		{
		}
	}
}
