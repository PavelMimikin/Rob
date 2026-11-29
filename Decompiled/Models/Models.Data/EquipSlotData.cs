using Framework.Replication.Data;
using Framework.Replication.Data.Primitive;
using Models.References.Inventory;

namespace Models.Data;

public class EquipSlotData : CompositeData
{
	public IPrimitiveData<InventoryItemDescription> Item { get; }

	public IPrimitiveData<int> Durability { get; }
}
