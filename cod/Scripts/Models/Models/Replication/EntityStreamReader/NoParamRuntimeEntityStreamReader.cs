using Framework.Core.BinaryStream;
using Models.Replication.ReplicationIndexes;

namespace Models.Replication.EntityStreamReader
{
	public class NoParamRuntimeEntityStreamReader : RuntimeEntityStreamReader
	{
		public NoParamRuntimeEntityStreamReader(int maxCount, ReplicationIndexesMap replicationIndexesMap)
			: base(0, null)
		{
		}

		protected override bool TryReadParams(int entityId, IBinaryReadStream stream)
		{
			return false;
		}
	}
}
