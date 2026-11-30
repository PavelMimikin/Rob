using Core.Updater;
using Game.Battle.Prediction.Models;
using Models.Models.WorldEntities;

namespace Game.Battle.Prediction.Updaters
{
	public class TimelineCollectEntitiesUpdater : IUpdater
	{
		private readonly TimelineEntitiesModel _entities;

		private readonly IBattleEntitiesModel _battleEntitiesModel;

		private readonly WorldEntitiesModel _worldEntitiesModel;

		public TimelineCollectEntitiesUpdater(TimelineEntitiesModel entities, IBattleEntitiesModel battleEntitiesModel)
		{
		}

		public void Update()
		{
		}
	}
}
