using ClientCore.Time;
using Core.Updater;
using Game.Battle.Prediction.Models;

namespace Game.Battle.Prediction.Updaters
{
	public class TimelineEntitiesTimeOffsetTargetUpdater : IUpdater
	{
		private readonly TimelineEntitiesModel _entities;

		private readonly TimelineExtrapolateAroundEntityModel _extrapolateAroundEntity;

		private readonly TimeModel _time;

		public TimelineEntitiesTimeOffsetTargetUpdater(TimelineEntitiesModel entities, TimelineExtrapolateAroundEntityModel extrapolateAroundEntity, TimeModel time)
		{
		}

		public void Update()
		{
		}

		private void CalculateTargetTimeOffsetsWhenPlayerExtrapolateAround()
		{
		}

		private void CalculateTargetTimeOffsetsWhenPlayerNotExtrapolateAround()
		{
		}
	}
}
