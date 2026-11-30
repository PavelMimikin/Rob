using Core.Updater;
using Game.Battle.Entities.Car.Soaking;
using Game.Battle.Prediction.Models;
using Models.Models.Car;

namespace Game.Battle.EntityModel.Car
{
	public class SpawnCarClearWaterUpdater : IUpdater
	{
		private readonly IBattleEntitiesModel _battleEntitiesModel;

		private readonly CarModel _serverModel;

		private readonly TimelineTimeOffsetModel _carTimeOffset;

		private readonly CarSoakingView _carSoakingView;

		private long _last;

		public SpawnCarClearWaterUpdater(IBattleEntitiesModel battleEntitiesModel, CarModel serverModel, TimelineTimeOffsetModel carTimeOffset, CarSoakingView carSoakingView)
		{
		}

		public void Update()
		{
		}
	}
}
