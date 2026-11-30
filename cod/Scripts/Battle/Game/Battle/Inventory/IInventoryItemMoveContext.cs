using Models.Models.InventoryModel;
using Models.Models.InventorySlotModel;
using Models.References.Inventory;

namespace Game.Battle.Inventory
{
	public interface IInventoryItemMoveContext : IItemMoveContext
	{
		IInventoryModel Inventory { get; }

		IInventorySlotModel Slot { get; }

		static IInventoryItemMoveContext Create(CurrentInventoryModel.IInventory currentInventoryModel, InventorySlotDescription slotDescription)
		{
			return null;
		}
	}
}
