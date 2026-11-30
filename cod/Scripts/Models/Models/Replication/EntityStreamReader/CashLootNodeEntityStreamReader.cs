using Framework.Replication.Enum;
using Models.References.CashLootNode;

namespace Models.Replication.EntityStreamReader
{
	public class CashLootNodeEntityStreamReader : LocationEntityStreamReader<LocationCashLootNodeDescription>
	{
		public CashLootNodeEntityStreamReader(ReadOnlyEnum<LocationCashLootNodeDescription> @enum)
			: base((ReadOnlyEnum<LocationCashLootNodeDescription>)null)
		{
		}

		protected override int GetEntityId(LocationCashLootNodeDescription description)
		{
			return 0;
		}
	}
}
