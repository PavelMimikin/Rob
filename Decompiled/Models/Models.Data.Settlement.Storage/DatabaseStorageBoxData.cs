using Framework.Replication.Data;

namespace Models.Data.Settlement.Storage;

public class DatabaseStorageBoxData : CompositeData
{
	public InventoryData Inventory { get; }

	public InventoryRevealIdData InventoryRevealId { get; }

	public BreachEntityData BreachEntityData { get; }
}
