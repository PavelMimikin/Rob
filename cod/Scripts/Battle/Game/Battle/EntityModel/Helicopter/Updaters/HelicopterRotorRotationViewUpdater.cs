using Core.Updater;
using Game.Battle.Entities.Helicopter.Views;
using Game.Battle.EntityModel.Helicopter.Models;

namespace Game.Battle.EntityModel.Helicopter.Updaters
{
	public class HelicopterRotorRotationViewUpdater : IUpdater
	{
		private readonly HelicopterRotorClientModel _rotorClientModel;

		private readonly HelicopterRotorView _view;

		public HelicopterRotorRotationViewUpdater(HelicopterRotorClientModel rotorClientModel, HelicopterRotorView view)
		{
		}

		public void Update()
		{
		}
	}
}
