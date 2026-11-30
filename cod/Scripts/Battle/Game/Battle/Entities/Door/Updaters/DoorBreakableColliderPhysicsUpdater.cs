using Core.Updater;
using Models.Models.DoorBreakableCollider;
using Models.Models.PhysicsScene;

namespace Game.Battle.Entities.Door.Updaters
{
	public class DoorBreakableColliderPhysicsUpdater : IUpdater
	{
		private readonly DoorBreakableColliderModel _breakableColliderServerModel;

		private readonly PhysicsSceneModel _physicsSceneModel;

		private bool _isBroken;

		public DoorBreakableColliderPhysicsUpdater(DoorBreakableColliderModel breakableColliderServerModel, PhysicsSceneModel physicsSceneModel)
		{
		}

		public void Update()
		{
		}
	}
}
