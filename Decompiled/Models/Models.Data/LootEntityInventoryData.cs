using Framework.Replication.Data;
using Framework.Replication.Data.Primitive;

namespace Models.Data;

public class LootEntityInventoryData : CompositeData
{
	public IPrimitiveData<string> Name { get; }

	public IPrimitiveData<string> ClanTag { get; }

	public PublicIdData PublicId { get; }

	public InventoryData Inventory { get; }

	public InventoryRevealIdData InventoryRevealId { get; }

	public IPrimitiveData<int> DynamicLineCount { get; }
}
