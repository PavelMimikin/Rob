using ClientCore.Models.BattleEntityDataModels;
using ClientCore.Prediction;
using Core.Updater;

namespace Game.Battle.Prediction
{
	public class VehicleStopPredictionUpdater : IUpdater
	{
		private readonly IBattleEntitiesModel _battleEntitiesModel;

		private readonly IBattleEntityDataModels _battleEntityDataModels;

		private readonly PredictionSimulationModel _predictionSimulationModel;

		public VehicleStopPredictionUpdater(IBattleEntitiesModel battleEntitiesModel, IBattleEntityDataModels battleEntityDataModels, PredictionSimulationModel predictionSimulationModel)
		{
		}

		public void Update()
		{
		}

		private bool IsVehicleNeedStopPrediction()
		{
			return false;
		}

		private void StopVehiclePrediction()
		{
		}
	}
}
