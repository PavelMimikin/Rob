using Game.Battle.CollectionDialog;
using Game.Global.Inventory.Reveal.Models;
using Models.Models.InventoryItemModel;
using Models.Models.InventoryModel;
using Models.Models.InventorySlotModel;
using Models.References.Inventory;

namespace Game.Battle.Inventory;

public class ChipsItemMoveContext : IInventoryItemMoveContext, IItemMoveContext
{
	public IInventoryModel Inventory => null;

	public int EntityId { get; }

	public ChipsInventoryModel ChipsInventory { get; }

	public IInventorySlotModel Slot { get; }

	public IInventoryItemModel ItemModel => null;

	public IRevealContainerModel RevealContainerModel => null;

	public bool Revealed => false;

	public int Count => 0;

	public int Ammo => 0;

	public int Durability => 0;

	public int CumulativePoints => 0;

	public ChipsItemMoveContext(int entityId, ChipsInventoryModel inventory, InventorySlotDescription slotDescription)
	{
	}
}
