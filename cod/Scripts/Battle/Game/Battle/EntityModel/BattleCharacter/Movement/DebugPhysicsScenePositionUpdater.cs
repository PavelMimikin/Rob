using Core.Updater;
using Models.Models.CharacterController;
using Models.Models.PhysicsScene;
using Models.Physics.PhysicsBodies;

namespace Game.Battle.EntityModel.BattleCharacter.Movement
{
	public class DebugPhysicsScenePositionUpdater : IUpdater
	{
		private readonly PhysicsSceneModel _physicsSceneModel;

		private readonly PhysicsBodyId _bodyId;

		private readonly CharacterControllerModel _characterControllerModel;

		public DebugPhysicsScenePositionUpdater(PhysicsSceneModel physicsSceneModel, PhysicsBodyId bodyId, CharacterControllerModel characterControllerModel)
		{
		}

		public void Update()
		{
		}
	}
}
