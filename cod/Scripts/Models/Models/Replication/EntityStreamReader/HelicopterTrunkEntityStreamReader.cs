using Framework.Core.BinaryStream;
using Models.Replication.EntitiesParams;
using Models.Replication.ReplicationIndexes;

namespace Models.Replication.EntityStreamReader
{
	public class HelicopterTrunkEntityStreamReader : RuntimeEntityStreamReader
	{
		private readonly EntitiesParamsModel _paramsModel;

		public HelicopterTrunkEntityStreamReader(EntitiesParamsModel paramsModel, int maxCount, ReplicationIndexesMap replicationIndexesMap)
			: base(0, null)
		{
		}

		protected override bool TryReadParams(int entityId, IBinaryReadStream stream)
		{
			return false;
		}
	}
}
