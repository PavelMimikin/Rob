using Core.Updater;
using Framework.Core.Now;
using Game.Battle.Entities.Car.Models;
using Game.Battle.EntityModel.Car;
using Game.Battle.EntityModel.Car.Wheel;
using Models.Models.CarTireFrictionSettings;
using Models.References.Car;

namespace Game.Battle.Entities.Car
{
	public class CarWheelStateEntityModelUpdater : IUpdater
	{
		private readonly CarClientModel _clientModel;

		private readonly CarDescription _carDescription;

		private readonly CarTireFrictionSettingsModel _tireFrictionSettings;

		private readonly ISetNow _now;

		public CarWheelStateEntityModelUpdater(CarClientModel clientModel, CarDescription carDescription, CarTireFrictionSettingsModel tireFrictionSettings, ISetNow now)
		{
		}

		public void Update()
		{
		}

		private void UpdateAxleState(CarClientData carClientData, CarWheelClientData leftWheelClientData, CarWheelClientData rightWheelClientData, CarAxleClientModel axleClientModel, bool isForward)
		{
		}

		private bool IsWheelSlipping(CarWheelClientData carWheelClientData)
		{
			return false;
		}
	}
}
