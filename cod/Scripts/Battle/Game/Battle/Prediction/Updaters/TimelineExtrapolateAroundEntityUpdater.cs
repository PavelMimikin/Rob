using Core.Updater;
using Game.Battle.Prediction.Models;

namespace Game.Battle.Prediction.Updaters
{
	public class TimelineExtrapolateAroundEntityUpdater : IUpdater
	{
		private readonly TimelineEntitiesModel _entities;

		private readonly TimelineExtrapolateAroundEntityModel _extrapolateAroundEntity;

		private readonly IBattleEntitiesModel _battleEntitiesModel;

		public TimelineExtrapolateAroundEntityUpdater(TimelineEntitiesModel entities, TimelineExtrapolateAroundEntityModel extrapolateAroundEntity, IBattleEntitiesModel battleEntitiesModel)
		{
		}

		public void Update()
		{
		}
	}
}
