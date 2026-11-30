using System.Collections.Generic;
using ClientCore.ApplyDataUpdater;
using ClientCore.BattleIncomingPackets;
using ClientCore.BattleIncomingPackets.Model;
using ClientCore.DataTickModel;
using ClientCore.DebugShots.IncomingDebugShotsModel;
using ClientCore.Models.CheatModel;
using ClientCore.Models.DelayedResponsesModel;
using ClientCore.PhysicsDebug.IncomingPhysicsDebugDataModel;
using ClientCore.ReadClientNotificationSerializer;
using ClientCore.ReplicationDebug;
using ClientCore.Time;
using Core.Updater;
using Framework.Core.BinaryStream;
using Game.Battle.NetStats;
using Game.Battle.NetStats.PacketStats;
using Game.Global.Analytics;
using Game.Global.EpicOnlineServices;
using Game.Global.Settings;
using Models.ClientNotification;
using Models.Replication.NetworkPacketHeader;
using Models.Replication.PhysicsDebug.PhysicsDebugTickDataSerializer;
using Models.Replication.ShotDebug.ShotDebugInfoSerializer;
using Network.Connection;

namespace Game.Battle.Network
{
	public class BattleIncomingPacketsUpdater : IUpdater
	{
		private const long DataStallMs = 400L;

		private readonly IRoomConnection _roomConnection;

		private readonly IDataTickModel _dataTickModel;

		private readonly IBattleDataPacketsModel<BattleDataPacket> _packetsModel;

		private readonly TimeModel _timeModel;

		private readonly ReceivedRequestsModel _receivedRequestsModel;

		private readonly ICollection<ClientNotification> _clientNotifications;

		private readonly IIncomingDebugShotsModel _incomingDebugShotsModel;

		private readonly IIncomingPhysicsDebugDataModel _incomingPhysicsDebugDataModel;

		private readonly ICheatModel _cheatModel;

		private readonly IReadClientNotificationSerializer _readClientNotificationSerializer;

		private readonly IDelayedResponsesModel _delayedResponsesModel;

		private readonly IPhysicsDebugTickDataSerializer _physicsDebugTickDataSerializer;

		private readonly DebugNetModel _debugNetModel;

		private readonly PacketStatsModel _packetStatsModel;

		private readonly IShotDebugInfoSerializer _debugShotsInfoSerializer;

		private readonly DebugBattleReplicationModel _debugBattleReplicationModel;

		private readonly GameSettingsModel _gameSettingModel;

		private readonly EosAntiCheatModel _eosAntiCheatModel;

		private readonly BattleReplicationStatsModel _battleReplicationStatsModel;

		private readonly BattleReadyForUpdatesModel _readyForUpdatesModel;

		public BattleIncomingPacketsUpdater(IRoomConnection roomConnection, IDataTickModel dataTickModel, IBattleDataPacketsModel<BattleDataPacket> packetsModel, TimeModel timeModel, ReceivedRequestsModel receivedRequestsModel, ICollection<ClientNotification> clientNotifications, IIncomingDebugShotsModel incomingDebugShotsModel, IIncomingPhysicsDebugDataModel incomingPhysicsDebugDataModel, ICheatModel cheatModel, IReadClientNotificationSerializer readClientNotificationSerializer, IDelayedResponsesModel delayedResponsesModel, IPhysicsDebugTickDataSerializer physicsDebugTickDataSerializer, DebugNetModel debugNetModel, PacketStatsModel packetStatsModel, IShotDebugInfoSerializer debugShotsInfoSerializer, DebugBattleReplicationModel debugBattleReplicationModel, GameSettingsModel gameSettingModel, EosAntiCheatModel eosAntiCheatModel, BattleReplicationStatsModel battleReplicationStatsModel, BattleReadyForUpdatesModel readyForUpdatesModel)
		{
		}

		public void Update()
		{
		}

		private bool TryReadPacket(BattleNetworkPacketType battleNetworkPacketType, IBinaryReadStream stream, int packetSize, long clientReceiveTs, long currentDataTickIndex, bool isPacketStatsEnabled)
		{
			return false;
		}

		private void CountDataStall(long clientReceiveTs)
		{
		}

		private bool WasDataReceivedInBattle()
		{
			return false;
		}

		private bool TryReadInputsBufferTimes(IBinaryReadStream stream)
		{
			return false;
		}

		private void AddPacketStat(NetworkStatsPacketType networkStatsPacketType, int size)
		{
		}
	}
}
