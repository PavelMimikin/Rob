using Framework.Replication.Data;

namespace Models.Data.Settlement.Storage;

public class StorageBoxInventoryData : CompositeData
{
	public InventoryData Inventory { get; }

	public InventoryRevealIdData InventoryRevealId { get; }

	public StorageBoxInventoryData()
	{
	}

	public StorageBoxInventoryData(InventoryData inventory, InventoryRevealIdData inventoryRevealIdData)
	{
	}
}
