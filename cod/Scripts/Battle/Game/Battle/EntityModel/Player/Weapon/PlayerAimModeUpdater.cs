using Core.Updater;
using Game.Battle.Inputs;
using Models.Prediction.BattleInput;

namespace Game.Battle.EntityModel.Player.Weapon
{
	public class PlayerAimModeUpdater : IUpdater
	{
		private readonly IBattleEntitiesModel _battleEntitiesModel;

		private readonly BattleInputModel _battleInputModel;

		private readonly InputModel _aimModeInputModel;

		public PlayerAimModeUpdater(IBattleEntitiesModel battleEntitiesModel, BattleInputModel battleInputModel, InputModel aimModeInputModel)
		{
		}

		public void Update()
		{
		}
	}
}
