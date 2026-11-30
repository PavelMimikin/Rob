using ClientCore.Time;
using Core.Updater;
using Models.Models.PhysicsScene;

namespace Game.Battle.EntityModel.BattleCharacter
{
	public class BattleCharacterControllerRigidBodyEnabledUpdater : IUpdater
	{
		private readonly int _playerEntityId;

		private readonly IBattleEntitiesModel _battleEntitiesModel;

		private readonly TimeModel _time;

		private readonly PhysicsSceneModel _physicsSceneModel;

		private long _previousTickIndex;

		public BattleCharacterControllerRigidBodyEnabledUpdater(int playerEntityId, IBattleEntitiesModel battleEntitiesModel, TimeModel time, PhysicsSceneModel physicsSceneModel)
		{
		}

		public void Update()
		{
		}
	}
}
