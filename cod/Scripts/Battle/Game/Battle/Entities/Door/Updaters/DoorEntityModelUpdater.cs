using Core.Updater;
using Models.Models.Door;
using Models.Models.PhysicsScene;

namespace Game.Battle.Entities.Door.Updaters
{
	public class DoorEntityModelUpdater : IUpdater
	{
		private readonly IUpdater _updater;

		public DoorEntityModelUpdater(PhysicsSceneModel physicsSceneModel, DoorModel doorModel)
		{
		}

		public void Update()
		{
		}
	}
}
