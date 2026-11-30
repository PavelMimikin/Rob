using System.Collections.Generic;
using ClientCore.DataModel;
using ClientCore.DataUpdatesModel;
using ClientCore.Models.BattleEntityDataModels;
using ClientCore.Replication.LocationDescriptionEntitiesDataModel;
using ClientCore.Replication.ReplicatedEntitiesEventsData;
using ClientCore.ReplicationDebug;
using ClientCore.UpdatedEntitiesModel;
using Framework.Core.BinaryStream;
using Framework.Replication.Serializer.Binary.Read;
using Framework.Replication.Serializer.Binary.Write;
using Models.Replication.BattleEntityDescription;
using Models.Replication.BattleEntityReadDescription;
using Models.Replication.ReplicationIndexes;

namespace ClientCore.Replication.ReadBattleEntitiesSerializer
{
	public class ReadBattleEntitiesSerializer : IReadBattleEntitiesSerializer
	{
		private readonly IBattleEntityDataModels _battleEntityDataModels;

		private readonly IDataUpdatesModel _dataUpdatesModel;

		private readonly IUpdatedEntitiesModel _updatedEntitiesModel;

		private readonly IReplicatedEntitiesEventsData _replicatedEntitiesEventsData;

		private readonly Dictionary<int, IDataModel> _cachedData;

		private readonly ILocationDescriptionEntitiesDataModel _locationDescriptionEntitiesDataModel;

		private readonly IReadBinarySerializer _readFromSerializer;

		private readonly IReadBinarySerializer _readUpdateSerializer;

		private readonly IWriteBinarySerializer _writeSerializer;

		private readonly IPooledBinaryWriteStream _writeStream;

		private readonly DebugBattleReplicationModel _debugBattleReplicationModel;

		private readonly BattleEntityReadDescriptions _battleEntityReadDescriptions;

		private readonly ReplicationIndexesMaps _replicationIndexesMaps;

		private readonly Dictionary<int, BattleEntityReplicationDescription> _entityReplicationDescriptions;

		public ReadBattleEntitiesSerializer(IBattleEntityDataModels battleEntityDataModels, IDataUpdatesModel dataUpdatesModel, IUpdatedEntitiesModel updatedEntitiesModel, BattleEntityReadDescriptions battleEntityReadDescriptions, IReplicatedEntitiesEventsData replicatedEntitiesEventsData, Dictionary<int, IDataModel> cachedData, ClientCore.Replication.LocationDescriptionEntitiesDataModel.LocationDescriptionEntitiesDataModel locationDescriptionEntitiesDataModel, IReadBinarySerializer readFromSerializer, IReadBinarySerializer readUpdateSerializer, IWriteBinarySerializer writeSerializer, IPooledBinaryWriteStream writeStream, DebugBattleReplicationModel debugBattleReplicationModel, ReplicationIndexesMaps replicationIndexesMaps)
		{
		}

		public void ReadWhole(IBinaryReadStream stream, long tickIndex)
		{
		}

		public void ReadDiff(IBinaryReadStream stream, long fromTickIndex, long toTickIndex)
		{
		}

		private bool TryGetDataModel(int entityId, BattleEntityReadDescription battleEntityReadDescription, out IDataModel dataModel)
		{
			dataModel = null;
			return false;
		}

		private void SaveUpdate(int id, IDataModel dataModel, IBinaryReadStream stream, long tickIndex, IReadBinarySerializer serializer)
		{
		}

		private void RemoveEntityReplicationIndex(int entityId)
		{
		}
	}
}
