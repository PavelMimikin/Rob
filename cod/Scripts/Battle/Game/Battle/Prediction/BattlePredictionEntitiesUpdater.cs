using ClientCore.DataModels;
using ClientCore.DataUpdatesModel;
using ClientCore.Prediction;
using ClientCore.Time;
using Core.Updater;

namespace Game.Battle.Prediction
{
	public class BattlePredictionEntitiesUpdater : IUpdater
	{
		private readonly IUpdater _updater;

		public BattlePredictionEntitiesUpdater(IBattleEntitiesModel battleEntitiesModel, IDataModels dataModels, IDataUpdatesModel dataUpdatesModel, PredictionSimulationModel predictionSimulationModel, TimeModel time)
		{
		}

		public void Update()
		{
		}
	}
}
