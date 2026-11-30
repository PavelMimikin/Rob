using Core.Updater;

namespace Game.Battle.Car.Stats
{
	public class CarStatsDebugUpdater : IUpdater
	{
		private readonly CarStatsDebugView _view;

		private readonly CarStatsDebugModel _carStatsModel;

		private readonly BattleModel _battleModel;

		private readonly IBattleEntitiesModel _battleEntitiesModel;

		private bool _isInsideCar;

		public CarStatsDebugUpdater(CarStatsDebugView view, CarStatsDebugModel carStatsModel, BattleModel battleModel)
		{
		}

		public void Update()
		{
		}
	}
}
