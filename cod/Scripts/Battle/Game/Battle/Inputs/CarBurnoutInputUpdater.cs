using Core.Updater;
using Models.Prediction.BattleInput;

namespace Game.Battle.Inputs
{
	public class CarBurnoutInputUpdater : IUpdater
	{
		private readonly InputModel _carBurnoutInputModel;

		private readonly IBattleEntitiesModel _battleEntitiesModel;

		private readonly BattleInputModel _battleInputModel;

		public CarBurnoutInputUpdater(InputModel carBurnoutInputModel, IBattleEntitiesModel battleEntitiesModel, BattleInputModel battleInputModel)
		{
		}

		public void Update()
		{
		}
	}
}
