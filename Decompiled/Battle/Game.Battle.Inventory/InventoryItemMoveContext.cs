using Game.Global.Inventory.Reveal.Models;
using Models.Models.InventoryItemModel;
using Models.Models.InventoryModel;
using Models.Models.InventorySlotModel;
using Models.References.Inventory;

namespace Game.Battle.Inventory;

public class InventoryItemMoveContext : IInventoryItemMoveContext, IItemMoveContext
{
	public IInventoryModel Inventory { get; }

	public IInventorySlotModel Slot { get; }

	public IInventoryItemModel ItemModel => null;

	public IRevealContainerModel RevealContainerModel { get; }

	public bool Revealed => false;

	public int Count => 0;

	public int Ammo => 0;

	public int Durability => 0;

	public int CumulativePoints => 0;

	public InventoryItemMoveContext(IRevealContainerModel revealContainerModel, IInventoryModel inventory, IInventorySlotModel slot)
	{
	}

	public InventoryItemMoveContext(IRevealContainerModel revealContainerModel, IInventoryModel inventory, InventorySlotDescription slotDescription)
	{
	}
}
