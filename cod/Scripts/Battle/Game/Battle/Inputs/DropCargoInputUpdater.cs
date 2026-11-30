using Core.Updater;
using Models.Prediction.BattleInput;

namespace Game.Battle.Inputs
{
	public class DropCargoInputUpdater : IUpdater
	{
		private readonly IBattleEntitiesModel _battleEntitiesModel;

		private readonly InputModel _inputModel;

		private readonly BattleInputModel _battleInputModel;

		public DropCargoInputUpdater(BattleModel battleModel)
		{
		}

		public void Update()
		{
		}
	}
}
