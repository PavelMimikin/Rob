using Framework.Core.BinaryStream;
using Models.Replication.EntitiesParams;
using Models.Replication.ReplicationIndexes;

namespace Models.Replication.EntityStreamReader
{
	public class PlotKinematicObjectsControllerEntityStreamReader : RuntimeEntityStreamReader
	{
		private readonly EntitiesParamsModel _entitiesParamsModel;

		public PlotKinematicObjectsControllerEntityStreamReader(EntitiesParamsModel entitiesParamsModel, int maxCount, ReplicationIndexesMap replicationIndexesMap)
			: base(0, null)
		{
		}

		protected override bool TryReadParams(int entityId, IBinaryReadStream stream)
		{
			return false;
		}

		private bool TryReadIndex(IBinaryReadStream stream, out int index)
		{
			index = default(int);
			return false;
		}
	}
}
