using Core;
using Core.Updater;
using Game.Global;
using Game.Targets;

namespace Game.Battle.EntityModel.CargoExchanger
{
	public class CargoExchangerEntityViewUpdater : IUpdater
	{
		private readonly IUpdater _updater;

		public CargoExchangerEntityViewUpdater(CargoExchangerEntityModel exchangerEntityModel, CargoExchangerView cargoExchangerEntityView, BattleModel battleModel, ITargetSubsystem targetSubsystem, BattleScreenContent battleScreenContent, GlobalModel globalModel, IRegisterDisposable registerDisposable)
		{
		}

		public void Update()
		{
		}
	}
}
