using System.Collections.Generic;
using ClientCore.BattleIncomingPackets;
using ClientCore.BattleIncomingPackets.Model;
using ClientCore.DataModel;
using ClientCore.DataModels;
using ClientCore.DataTickModel;
using ClientCore.DataUpdatesModel;
using ClientCore.Models.CheatModel;
using ClientCore.Replication.LocationDescriptionEntitiesDataModel;
using ClientCore.Replication.ReadBattleEntitiesSerializer;
using ClientCore.Replication.ReadCharacterSerializer;
using ClientCore.Replication.ReadPlayerSerializer;
using ClientCore.Replication.ReplicatedEntitiesEventsData;
using ClientCore.ReplicationDebug;
using ClientCore.Time;
using ClientCore.UpdatedEntitiesModel;
using Framework.Core.BinaryStream;
using Framework.Replication.Data.Primitive;
using Framework.Replication.Serializer.Binary.Read;
using Framework.Replication.Serializer.Binary.Write;
using Models.References;
using Models.References.Battle;
using Models.Replication.BattleEntityReadDescription;
using Models.Replication.ReplicationIndexes;

namespace ClientCore.ApplyDataUpdater
{
	public class ApplyDataUpdater : IApplyDataUpdater
	{
		private readonly BattleModeDescription _battleMode;

		private readonly BattleUserTypeDescription _userType;

		private readonly IDataModels _dataModels;

		private readonly ClientCore.DataTickModel.DataTickModel _dataTickModel;

		private readonly IBattleDataPacketsModel<BattleDataPacket> _packetsModel;

		private readonly TimeModel _time;

		private readonly ICheatModel _cheatModel;

		private readonly DebugBattleReplicationModel _debugBattleReplicationModel;

		private readonly IPrimitiveData<PlayerRoleDescription> _roleData;

		private readonly IReadBinarySerializer _readFromSerializer;

		private readonly IReadBattleEntitiesSerializer _battleEntitiesSerializer;

		private readonly IReadPlayerSerializer _playerSerializer;

		private readonly IReadCharacterSerializer _characterSerializer;

		private readonly List<BattleDataPacket> _packetsResult;

		public ApplyDataUpdater(BattleModeDescription battleMode, int playerEntityId, BattleUserTypeDescription userType, IDataModels dataModels, ClientCore.DataTickModel.DataTickModel dataTickModel, IBattleDataPacketsModel<BattleDataPacket> packetsModel, TimeModel time, BattleEntityReadDescriptions battleEntityReadDescriptions, IUpdatedEntitiesModel updatedEntitiesModel, IDataUpdatesModel dataUpdatesModel, ICheatModel cheatModel, IReplicatedEntitiesEventsData replicatedEntitiesEventsData, Dictionary<int, IDataModel> cachedData, LocationDescriptionEntitiesDataModel locationDescriptionEntitiesDataModel, IReadBinarySerializer readFromSerializer, IReadBinarySerializer readUpdateSerializer, IWriteBinarySerializer writeSerializer, IPooledBinaryWriteStream writeStream, DebugBattleReplicationModel debugBattleReplicationModel, ReplicationIndexesMaps replicationIndexesMaps)
		{
		}

		public void Update()
		{
		}

		private void ApplyBattleDataPacket(BattleDataPacket packet)
		{
		}

		private void ReadWholeData(PlayerRoleDescription role, long tickIndex, IBinaryReadStream stream)
		{
		}

		private void ReadDiffData(PlayerRoleDescription role, long fromTickIndex, long toTickIndex, IBinaryReadStream stream)
		{
		}

		private void UpdateBackups(long newBackupTickIndex, long oldBackupTickIndex)
		{
		}

		private void UpdateLastServerUpdateTs(long tickIndex)
		{
		}

		private PlayerRoleDescription ReadRoleFromStream(IBinaryReadStream stream)
		{
			return null;
		}
	}
}
