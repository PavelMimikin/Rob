using Core.Updater;
using Models.Prediction.BattleInput;

namespace Game.Battle.Inputs
{
	public class CarHandBrakeInputUpdater : IUpdater
	{
		private readonly InputModel _carHandBrakeInputModel;

		private readonly BattleInputModel _battleInputModel;

		public CarHandBrakeInputUpdater(InputModel carHandBrakeInputModel, BattleInputModel battleInputModel)
		{
		}

		public void Update()
		{
		}
	}
}
