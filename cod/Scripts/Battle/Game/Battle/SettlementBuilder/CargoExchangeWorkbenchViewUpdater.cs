using Core;
using Core.Pool;
using Core.Updater;
using Game.Common;
using Game.Global;
using Game.Global.Localization;
using Game.Targets;
using Models.Models.CargoExchangeWorkbench;
using Models.Models.InteractRaycast;
using Models.References.CargoExchangeWorkbench;

namespace Game.Battle.SettlementBuilder
{
	public class CargoExchangeWorkbenchViewUpdater : IUpdater
	{
		private readonly IUpdater _updater;

		public CargoExchangeWorkbenchViewUpdater(CargoExchangeWorkbenchModel cargoExchangeWorkbenchModel, GlobalModel globalModel, BattleModel battleModel, GlobalScreenContent globalScreenContent, BattleScreenContent battleScreenContent, GlobalLocalizationKeys localizationKeys, ITargetSubsystem targetSubsystem, CargoExchangeWorkbenchView workbenchView, CargoExchangeWorkbenchDescription description, InputActions inputActions, InteractRaycastModel interactRaycastModel, UpdaterPool updaterPool, IRegisterDisposable registerDisposable)
		{
		}

		public void Update()
		{
		}
	}
}
