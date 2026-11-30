using ClientCore.Time;
using Core.Updater;
using Models.Models.PhysicsScene;

namespace Game.Battle.EntityModel.BattleCharacter
{
	public class BattleCharacterControllerColliderUpdater : IUpdater
	{
		private readonly int _playerEntityId;

		private readonly IBattleEntitiesModel _battleEntitiesModel;

		private readonly PhysicsSceneModel _physicsSceneModel;

		private readonly TimeModel _time;

		private long _previousTickIndex;

		public BattleCharacterControllerColliderUpdater(int playerEntityId, IBattleEntitiesModel battleEntitiesModel, PhysicsSceneModel physicsSceneModel, TimeModel time)
		{
		}

		public void Update()
		{
		}
	}
}
