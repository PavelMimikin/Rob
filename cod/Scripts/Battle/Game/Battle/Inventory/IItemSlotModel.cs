using Models.Models.InventoryItemModel;
using Models.References.Inventory;

namespace Game.Battle.Inventory
{
	public interface IItemSlotModel
	{
		InventoryItemDescription InventoryItemDescription { get; }

		IInventoryItemModel InventoryItemModel { get; }
	}
}
