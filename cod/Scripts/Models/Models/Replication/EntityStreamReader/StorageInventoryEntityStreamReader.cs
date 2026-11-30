using Framework.Core.BinaryStream;
using Models.Replication.EntitiesParams;
using Models.Replication.ReplicationIndexes;

namespace Models.Replication.EntityStreamReader
{
	public class StorageInventoryEntityStreamReader : RuntimeEntityStreamReader
	{
		private readonly EntitiesParamsModel _entitiesParamsModel;

		public StorageInventoryEntityStreamReader(EntitiesParamsModel entitiesParamsModel, int maxCount, ReplicationIndexesMap replicationIndexesMap)
			: base(0, null)
		{
		}

		protected override bool TryReadParams(int entityId, IBinaryReadStream stream)
		{
			return false;
		}
	}
}
