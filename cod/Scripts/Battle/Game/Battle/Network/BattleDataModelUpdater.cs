using System.Collections.Generic;
using ClientCore.ApplyDataUpdater;
using ClientCore.DataModels;
using ClientCore.DataTickModel;
using ClientCore.DataUpdatesModel;
using ClientCore.Replication.CachedDataUpdater;
using ClientCore.ReplicationDebug;
using ClientCore.Time;
using ClientCore.UpdatedEntitiesModel;
using Core.Updater;
using Game.Global.Analytics;
using Game.Global.EpicOnlineServices;
using Game.Global.Settings;
using Game.Shared.Models;
using Models.ClientNotification;
using Models.Models.RegionUserBattleRoom;
using Network.Connection;

namespace Game.Battle.Network
{
	public class BattleDataModelUpdater : IUpdater
	{
		private const long _dataCacheTime = 600000L;

		private readonly IApplyDataUpdater _applyDataUpdater;

		private readonly ICachedDataUpdater _cachedDataUpdater;

		private readonly BattleIncomingPacketsUpdater _battleIncomingPacketsUpdater;

		private readonly IUpdater _readyForUpdatesUpdater;

		private readonly TimeModel _time;

		public BattleDataModelUpdater(BattleModel battleModel, RegionUserBattleRoomModel battleRoomModel, ICollection<ClientNotification> clientNotifications, IRoomConnection roomConnection, DataTickModel dataTickModel, IDataUpdatesModel dataUpdatesModel, DataModels dataModels, IUpdatedEntitiesModel updatedEntitiesModel, ReceivedRequestsModel receivedRequestsModel, DebugBattleReplicationModel debugBattleReplicationModel, GameSettingsModel gameSettingsModel, EosAntiCheatModel eosAntiCheatModel, BattleReplicationStatsModel battleReplicationStatsModel, LoadingModel loadingModel)
		{
		}

		public void Update()
		{
		}
	}
}
