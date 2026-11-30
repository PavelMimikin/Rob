using Core;
using Core.Pool;
using Core.Updater;
using Game.Common;
using Game.Global;
using Game.Global.Localization;
using Game.Targets;
using Models.Models.CargoOpenWorkbench;
using Models.Models.InteractRaycast;
using Network.Connection;

namespace Game.Battle.SettlementBuilder
{
	public class CargoOpenWorkbenchViewUpdater : IUpdater
	{
		private readonly IUpdater _updater;

		public CargoOpenWorkbenchViewUpdater(CargoOpenWorkbenchModel cargoOpenWorkbenchModel, GlobalModel globalModel, BattleModel battleModel, GlobalScreenContent globalScreenContent, BattleScreenContent battleScreenContent, GlobalLocalizationKeys localizationKeys, IRoomConnection battleRoomConnection, ITargetSubsystem targetSubsystem, CargoOpenWorkbenchView workbenchView, CargoOpenWorkbenchViewDescriptions cargoOpenWorkbenchViewDescriptions, CargoOpenWorkbenchViewDescription viewDescription, InputActions inputActions, InteractRaycastModel interactRaycastModel, UpdaterPool updaterPool, IRegisterDisposable registerDisposable)
		{
		}

		public void Update()
		{
		}
	}
}
