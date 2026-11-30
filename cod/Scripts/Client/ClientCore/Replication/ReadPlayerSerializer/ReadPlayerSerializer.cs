using ClientCore.DataModels;
using ClientCore.ReplicationDebug;
using Framework.Core.BinaryStream;

namespace ClientCore.Replication.ReadPlayerSerializer
{
	public class ReadPlayerSerializer : IReadPlayerSerializer
	{
		private readonly IDataModels _dataModels;

		private readonly DebugBattleReplicationModel _debugBattleReplicationModel;

		public ReadPlayerSerializer(IDataModels dataModels, DebugBattleReplicationModel debugBattleReplicationModel)
		{
		}

		public void ReadWhole(IBinaryReadStream stream, long tickIndex)
		{
		}

		public void ReadDiff(IBinaryReadStream stream, long fromTickIndex, long toTickIndex)
		{
		}
	}
}
