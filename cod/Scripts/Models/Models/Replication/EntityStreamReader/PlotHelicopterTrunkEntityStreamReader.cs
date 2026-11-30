using Framework.Core.BinaryStream;
using Models.Replication.EntitiesParams;
using Models.Replication.ReplicationIndexes;

namespace Models.Replication.EntityStreamReader
{
	public class PlotHelicopterTrunkEntityStreamReader : RuntimeEntityStreamReader
	{
		private readonly EntitiesParamsModel _paramsModel;

		public PlotHelicopterTrunkEntityStreamReader(EntitiesParamsModel paramsModel, int maxCount, ReplicationIndexesMap replicationIndexesMap)
			: base(0, null)
		{
		}

		protected override bool TryReadParams(int entityId, IBinaryReadStream stream)
		{
			return false;
		}
	}
}
