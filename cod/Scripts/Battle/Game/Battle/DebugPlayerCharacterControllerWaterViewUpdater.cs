using Core.Updater;
using Models.Models.BattleCharacter;
using Models.Models.PhysicsScene;

namespace Game.Battle
{
	public class DebugPlayerCharacterControllerWaterViewUpdater : IUpdater
	{
		private readonly PhysicsSceneModel _physicsSceneModel;

		private readonly BattleCharacterModel _serverModel;

		public DebugPlayerCharacterControllerWaterViewUpdater(PhysicsSceneModel physicsSceneModel, BattleCharacterModel serverModel)
		{
		}

		public void Update()
		{
		}
	}
}
