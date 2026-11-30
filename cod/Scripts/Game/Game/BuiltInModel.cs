using System.Collections.Generic;
using Core;
using Game.Global;
using Game.Global.Analytics;
using Game.Global.EpicOnlineServices;
using Game.Global.ImprisonmentYears;
using Game.Global.ServerShutdownNotifications;
using Game.Shared;
using Game.Shared.Models;
using Game.Start;
using Inputs;
using Models.Models.RegionUserBattleRoom;
using Network.Config;
using Network.Connection;

namespace Game
{
	public class BuiltInModel
	{
		public readonly EndGameModel EndGameModel;

		public readonly CursorLockModel CursorLockModel;

		public readonly LinkedList<IInputHandler> InputHandlers;

		public readonly NetworkConfig NetworkConfig;

		public readonly ProxyAddressesModel ProxyAddressesModel;

		public readonly DeviceModel DeviceModel;

		public readonly InputActions InputActions;

		public readonly StartLoadingModel StartLoadingModel;

		public readonly LoadingModel LoadingModel;

		public readonly MaintenanceScreenModel MaintenanceScreenModel;

		public readonly NetworkStatusModel NetworkStatusModel;

		public readonly EosGlobalModel EosGlobalModel;

		public readonly AnalyticsGlobalModel AnalyticsGlobalModel;

		public RegionUserBattleRoomModel BattleRoomModel { get; set; }

		public IImprisonmentYearsReadonlyModel ImprisonmentYearsModel { get; set; }

		public BuiltInModel(EosGlobalModel eosGlobalModel, AnalyticsGlobalModel analyticsGlobalModel)
		{
		}
	}
}
