using ClientCore.DataModel;
using ClientCore.DataModels;
using ClientCore.DataUpdatesModel;
using ClientCore.Models.BattleEntityDataModels;
using ClientCore.Prediction;
using Core.Updater;

namespace Game.Battle.Prediction
{
	public class VehicleStartPredictionUpdater : IUpdater
	{
		private readonly IBattleEntitiesModel _battleEntitiesModel;

		private readonly IBattleEntityDataModels _battleEntityDataModels;

		private readonly IDataModel _playerCharacterDateModel;

		private readonly IDataUpdatesModel _dataUpdatesModel;

		private readonly PredictionSimulationModel _predictionSimulationModel;

		public VehicleStartPredictionUpdater(IBattleEntitiesModel battleEntitiesModel, IDataModels dataModels, IDataUpdatesModel dataUpdatesModel, PredictionSimulationModel predictionSimulationModel)
		{
		}

		public void Update()
		{
		}

		private bool IsVehicleNeedStartPrediction()
		{
			return false;
		}

		private void StartVehiclePrediction()
		{
		}

		private void AddVehicleToSimulation(int vehicleEntityId, IDataModel vehicleDataModel)
		{
		}
	}
}
