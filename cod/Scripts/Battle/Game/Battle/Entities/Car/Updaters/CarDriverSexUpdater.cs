using Core.Updater;
using Models.Models.VehicleSeats;

namespace Game.Battle.Entities.Car.Updaters
{
	public class CarDriverSexUpdater : IUpdater
	{
		private readonly CarEntityView _view;

		private readonly IBattleEntitiesModel _battleEntitiesModel;

		private readonly VehicleSeatsModel _carSeatsModel;

		private bool _isMale;

		public CarDriverSexUpdater(CarEntityView view, IBattleEntitiesModel battleEntitiesModel, VehicleSeatsModel carSeatsModel)
		{
		}

		public void Update()
		{
		}

		private bool IsDriverMaleOrEmpty()
		{
			return false;
		}
	}
}
