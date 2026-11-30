using ClientCore.Prediction;
using ClientCore.Time;
using Core.Updater;
using Game.Battle.Prediction.Models;
using Models.Models.WorldEntities;

namespace Game.Battle.Prediction.Updaters
{
	public class PhysicsPredictionEntitiesUpdater : IUpdater
	{
		private readonly IBattleEntitiesModel _battleEntitiesModel;

		private readonly WorldEntitiesModel _worldEntitiesModel;

		private readonly PredictionSimulationModel _predictionSimulationModel;

		private readonly TimelineEntitiesModel _entities;

		private readonly TimelineExtrapolateAroundEntityModel _extrapolateAroundEntity;

		private readonly TimeModel _time;

		public PhysicsPredictionEntitiesUpdater(IBattleEntitiesModel battleEntitiesModel, PredictionSimulationModel predictionSimulationModel, TimelineEntitiesModel entities, TimelineExtrapolateAroundEntityModel extrapolateAroundEntity, TimeModel time)
		{
		}

		public void Update()
		{
		}

		private void UpdateWithExtrapolateAround()
		{
		}

		private void UpdateWithoutExtrapolateAround()
		{
		}
	}
}
