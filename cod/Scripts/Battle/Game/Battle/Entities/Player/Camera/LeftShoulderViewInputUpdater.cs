using Core.Updater;
using Game.Battle.Inputs;
using Models.Prediction.BattleInput;

namespace Game.Battle.Entities.Player.Camera
{
	public class LeftShoulderViewInputUpdater : IUpdater
	{
		private readonly IBattleEntitiesModel _battleEntitiesModel;

		private readonly BattleInputModel _battleInputModel;

		private readonly InputModel _leftShoulderViewInputModel;

		public LeftShoulderViewInputUpdater(IBattleEntitiesModel battleEntitiesModel, BattleInputModel battleInputModel, InputModel leftShoulderViewInputModel)
		{
		}

		public void Update()
		{
		}
	}
}
