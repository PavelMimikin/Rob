using Framework.Core.BinaryStream;
using Models.Replication.ReplicationIndexes;

namespace Models.Replication.EntityStreamReader
{
	public abstract class RuntimeEntityStreamReader : IEntityStreamReader
	{
		private readonly int _maxCount;

		private readonly ReplicationIndexesMap _replicationIndexesMap;

		protected RuntimeEntityStreamReader(int maxCount, ReplicationIndexesMap replicationIndexesMap)
		{
		}

		public bool TryReadWithParams(IBinaryReadStream stream, out int entityId)
		{
			entityId = default(int);
			return false;
		}

		public bool TryReadWithoutParams(IBinaryReadStream stream, out int entityId)
		{
			entityId = default(int);
			return false;
		}

		private bool TryReadIndex(IBinaryReadStream stream, out int index)
		{
			index = default(int);
			return false;
		}

		protected abstract bool TryReadParams(int entityId, IBinaryReadStream stream);
	}
}
