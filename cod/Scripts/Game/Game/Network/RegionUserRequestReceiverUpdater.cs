using System.Collections.Generic;
using ClientCore.ApplyDataUpdater;
using ClientCore.Models.DelayedResponsesModel;
using ClientCore.ReadClientNotificationSerializer;
using ClientCore.Time;
using Core.Updater;
using Framework.Core.BinaryStream;
using Framework.Replication.Data;
using Game.Global;
using Game.Global.Clan.ClanSearch;
using Game.Global.RegionUserNotification;
using Models.ClientNotification;
using Models.Data.RealmInfo;
using Models.Models.RealmInfoSource;
using Models.Replication.ClanSummaryDataCollectionSerializer;
using Network.Connection;

namespace Game.Network
{
	public class RegionUserRequestReceiverUpdater : IUpdater
	{
		private readonly IRoomConnection _connection;

		private readonly IData _regionUserData;

		private readonly RegionUserNotificationModel _regionUserNotificationModel;

		private readonly ReceivedRequestsModel _receivedRequestsModel;

		private readonly IDelayedResponsesModel _delayedResponsesModel;

		private readonly ClanSearchDialogModel _clanSearchDialogModel;

		private readonly IReadClientNotificationSerializer _readClientNotificationSerializer;

		private readonly ClientServerShiftModel _shiftModel;

		private readonly List<ClientNotification> _readClientNotifications;

		private readonly IClanSummaryDataCollectionSerializer _clanSummaryDataCollectionSerializer;

		private readonly RealmInfoData _realmInfoData;

		private readonly RealmInfoSourceModel _realmInfoSourceModel;

		public RegionUserRequestReceiverUpdater(IRoomConnection connection, IData regionUserData, RealmInfoData realmInfoData, RealmInfoSourceModel realmInfoSourceModel, UserTimeModel timeModel, RegionUserNotificationModel regionUserNotificationModel, ReceivedRequestsModel receivedRequestsModel, IDelayedResponsesModel delayedResponsesModel, ClanSearchDialogModel clanSearchDialogModel)
		{
		}

		public void Update()
		{
		}

		private void ReadWhole(IBinaryReadStream stream, long ts, int rtt)
		{
		}

		private void ReadDiff(IBinaryReadStream stream, long ts, int rtt)
		{
		}

		private long ReadTs(IBinaryReadStream stream)
		{
			return 0L;
		}

		private static RealmInfoSource ReadRealmInfoSources(IBinaryReadStream stream)
		{
			return RealmInfoSource.None;
		}

		private void ResetTime(long serverTs, long clientReceiveTs, int rtt)
		{
		}

		private void AddClientServerShift(long serverTs, long clientReceiveTs, long rtt)
		{
		}
	}
}
