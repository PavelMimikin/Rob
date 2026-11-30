using ClientCore.Time;
using Core.Updater;
using Game.Battle.Prediction.Models;

namespace Game.Battle.Prediction.Updaters
{
	public class TimelineEntitiesTimeOffsetUpdater : IUpdater
	{
		private readonly TimelineEntitiesModel _entities;

		private readonly TimelineExtrapolateAroundEntityModel _extrapolateAroundEntity;

		private readonly TimeModel _time;

		private readonly IBattleEntitiesModel _battleEntitiesModel;

		private long _lastPlayerTs;

		public TimelineEntitiesTimeOffsetUpdater(TimelineEntitiesModel entities, TimelineExtrapolateAroundEntityModel extrapolateAroundEntity, TimeModel time, IBattleEntitiesModel battleEntitiesModel)
		{
		}

		public void Update()
		{
		}
	}
}
