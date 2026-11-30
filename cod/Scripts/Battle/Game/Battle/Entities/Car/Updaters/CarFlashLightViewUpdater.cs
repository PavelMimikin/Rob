using Core.Updater;
using Models.Models.CarSiren;

namespace Game.Battle.Entities.Car.Updaters
{
	public class CarFlashLightViewUpdater : IUpdater
	{
		private readonly CarHeadlightsView _view;

		private readonly CarSirenModel _sirenModel;

		private bool _isStarted;

		public CarFlashLightViewUpdater(CarHeadlightsView view, CarSirenModel sirenModel)
		{
		}

		public void Update()
		{
		}
	}
}
