using Framework.Replication.Data;
using Framework.Replication.Data.Primitive;
using Models.References.Buyer;

namespace Models.Data;

public class BuyerData : CompositeData
{
	public LocationBuyerDescription Description { get; }

	public IPrimitiveData<int> CashAmount { get; }

	public BuyerData(LocationBuyerDescription locationBuyerDescription)
	{
	}
}
