using Framework.Replication.Enum;
using Models.References.Buyer;

namespace Models.Replication.EntityStreamReader
{
	public class BuyerInventoryEntityStreamReader : LocationEntityStreamReader<LocationBuyerDescription>
	{
		public BuyerInventoryEntityStreamReader(ReadOnlyEnum<LocationBuyerDescription> @enum)
			: base((ReadOnlyEnum<LocationBuyerDescription>)null)
		{
		}

		protected override int GetEntityId(LocationBuyerDescription description)
		{
			return 0;
		}
	}
}
