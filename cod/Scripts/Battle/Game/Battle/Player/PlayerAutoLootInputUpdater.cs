using Core.Updater;
using Game.Battle.EntityModel;
using Models.Prediction.BattleInput;

namespace Game.Battle.Player
{
	public class PlayerAutoLootInputUpdater : IUpdater
	{
		private readonly BattleInputModel _battleInputModel;

		private readonly IBattleEntitiesModel _battleEntitiesModel;

		private bool _wasSent;

		public PlayerAutoLootInputUpdater(BattleInputModel battleInputModel, IBattleEntitiesModel battleEntitiesModel)
		{
		}

		public void Update()
		{
		}

		private void StartLootEntity(IEntityModel entityModel)
		{
		}
	}
}
