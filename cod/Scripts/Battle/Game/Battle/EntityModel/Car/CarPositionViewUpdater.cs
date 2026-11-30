using Core.Updater;
using Game.Battle.Entities.Car;

namespace Game.Battle.EntityModel.Car
{
	public class CarPositionViewUpdater : IUpdater
	{
		private readonly CarClientModel _model;

		private readonly CarEntityView _view;

		public CarPositionViewUpdater(CarClientModel model, CarEntityView view)
		{
		}

		public void Update()
		{
		}
	}
}
