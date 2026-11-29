using Game.Global.Inventory.Reveal.Models;
using Models.Models.InventoryItemModel;
using Models.Models.PocketSlotModel;
using Models.References.Inventory;

namespace Game.Battle.Inventory;

public class PocketItemMoveContext : IItemMoveContext
{
	public IPocketSlotModel Slot { get; }

	public InventorySlotDescription EmptyInventorySlotDescription { get; }

	public IInventoryItemModel ItemModel => null;

	public IRevealContainerModel RevealContainerModel => null;

	public bool Revealed => false;

	public int Count => 0;

	public int Ammo => 0;

	public int Durability => 0;

	public int CumulativePoints => 0;

	public PocketItemMoveContext(IPocketSlotModel slot)
	{
	}

	public PocketItemMoveContext(IPocketSlotModel slot, InventorySlotDescription emptyInventorySlotDescription)
	{
	}
}
