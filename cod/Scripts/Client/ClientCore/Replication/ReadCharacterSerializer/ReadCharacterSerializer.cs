using ClientCore.DataModel;
using ClientCore.DataUpdates;
using ClientCore.ReplicationDebug;
using Framework.Core.BinaryStream;
using Framework.Replication.Serializer.Binary.Read;

namespace ClientCore.Replication.ReadCharacterSerializer
{
	public class ReadCharacterSerializer : IReadCharacterSerializer
	{
		private readonly IDataModel _dataModel;

		private readonly IReadBinarySerializer _readFromSerializer;

		private readonly IReadBinarySerializer _readUpdateSerializer;

		private readonly IDataUpdates _dataUpdates;

		private readonly DebugBattleReplicationModel _debugBattleReplicationModel;

		public ReadCharacterSerializer(IDataModel dataModel, IDataUpdates dataUpdates, DebugBattleReplicationModel debugBattleReplicationModel)
		{
		}

		public void ReadWhole(IBinaryReadStream stream, long tickIndex)
		{
		}

		public void ReadDiff(IBinaryReadStream stream, long fromTickIndex, long toTickIndex)
		{
		}

		private void SaveUpdate(IBinaryReadStream stream, long tickIndex, IReadBinarySerializer serializer)
		{
		}
	}
}
