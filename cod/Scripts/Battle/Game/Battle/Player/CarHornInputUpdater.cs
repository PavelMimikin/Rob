using Core.Updater;
using Game.Battle.Inputs;
using Models.Prediction.BattleInput;

namespace Game.Battle.Player
{
	public class CarHornInputUpdater : IUpdater
	{
		private readonly InputModel _carHornInputModel;

		private readonly IBattleEntitiesModel _battleEntitiesModel;

		private readonly BattleInputModel _battleInputModel;

		public CarHornInputUpdater(InputModel carHornInputModel, IBattleEntitiesModel battleEntitiesModel, BattleInputModel battleInputModel)
		{
		}

		public void Update()
		{
		}
	}
}
