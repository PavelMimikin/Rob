using ClientCore.Models.BattleEntityDataModels;
using ClientCore.Prediction;
using Core.Updater;
using Game.Battle.Prediction.Data;
using Game.Battle.Prediction.Models;
using Models.Models.WorldEntities;

namespace Game.Battle.Prediction.Updaters
{
	public class PartialPredictionEntitiesUpdater : IUpdater
	{
		private readonly TimelineEntitiesModel _entities;

		private readonly WorldEntitiesModel _worldEntitiesModel;

		private readonly IBattleEntityDataModels _battleEntityDataModels;

		private readonly PredictionSimulationModel _predictionSimulationModel;

		public PartialPredictionEntitiesUpdater(TimelineEntitiesModel entities, WorldEntitiesModel worldEntitiesModel, IBattleEntityDataModels battleEntityDataModels, PredictionSimulationModel predictionSimulationModel)
		{
		}

		public void Update()
		{
		}

		private bool CalculateNewPartialPredictionState(TimelineTimeOffsetModel timeOffset, ref TimelineEntityData entity)
		{
			return false;
		}
	}
}
