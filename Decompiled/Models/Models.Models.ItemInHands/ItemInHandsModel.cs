using Framework.Replication.Data.Primitive;
using Models.Models.InventoryItemModel;
using Models.References.Inventory;

namespace Models.Models.ItemInHands;

public class ItemInHandsModel
{
	public IInventoryItemModel Current { get; }

	public ItemInHandsModel(IPrimitiveData<InventoryItemDescription> current)
	{
	}
}
