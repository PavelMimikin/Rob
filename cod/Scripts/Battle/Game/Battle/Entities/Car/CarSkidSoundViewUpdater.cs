using Core;
using Core.Updater;
using Game.Battle.Car;
using Game.Battle.EntityModel.Car;

namespace Game.Battle.Entities.Car
{
	public class CarSkidSoundViewUpdater : IUpdater
	{
		private readonly CarClientModel _carModel;

		private readonly CarEntityView _view;

		private readonly CarViewDescriptions _carViewDescriptions;

		private bool _isInsideCar;

		public CarSkidSoundViewUpdater(CarClientModel carModel, CarEntityView view, CarViewDescriptions carViewDescriptions, IRegisterDisposable registerDisposable)
		{
		}

		public void Update()
		{
		}

		private void StopSoundEmitters()
		{
		}

		private void PostSoundEmitters()
		{
		}

		private void UpdateWheelsEmittersActive()
		{
		}
	}
}
