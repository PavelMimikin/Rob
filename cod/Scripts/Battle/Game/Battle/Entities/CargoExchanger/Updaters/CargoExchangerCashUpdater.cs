using Core.Updater;
using Game.Battle.EntityModel.CargoExchanger;
using Models.Models.CargoExchanger;

namespace Game.Battle.Entities.CargoExchanger.Updaters
{
	public class CargoExchangerCashUpdater : IUpdater
	{
		private readonly CargoExchangerModel _cargoExchangerModel;

		private readonly CargoExchangerView _cargoExchangerView;

		private int _cargoCashAmount;

		public CargoExchangerCashUpdater(CargoExchangerModel cargoExchangerModel, CargoExchangerView cargoExchangerView)
		{
		}

		public void Update()
		{
		}
	}
}
