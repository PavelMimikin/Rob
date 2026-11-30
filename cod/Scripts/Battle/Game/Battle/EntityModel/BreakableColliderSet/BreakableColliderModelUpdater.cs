using Core.Updater;
using Game.Battle.Window;
using Models.Models.BreakableCollider;
using Models.Models.PhysicsScene;

namespace Game.Battle.EntityModel.BreakableColliderSet
{
	public class BreakableColliderModelUpdater : IUpdater
	{
		private readonly BreakableColliderModel _breakableColliderModel;

		private readonly WindowModels _windowModels;

		private readonly PhysicsSceneModel _physicsSceneModel;

		private bool _isBroken;

		public BreakableColliderModelUpdater(BreakableColliderModel breakableColliderModel, WindowModels windowModels, PhysicsSceneModel physicsSceneModel)
		{
		}

		public void Update()
		{
		}

		private void UpdateState(bool isBroken)
		{
		}

		private void UpdatePhysics()
		{
		}
	}
}
