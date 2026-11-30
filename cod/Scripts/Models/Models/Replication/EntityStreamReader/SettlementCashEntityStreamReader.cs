using Framework.Core.BinaryStream;
using Models.References;

namespace Models.Replication.EntityStreamReader
{
	public class SettlementCashEntityStreamReader : IEntityStreamReader
	{
		private readonly int _entityId;

		public SettlementCashEntityStreamReader(LocationSettlementCashDescription description)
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
	}
}
