using Game.Battle.TraderInventory;
using Game.Global.Inventory.Reveal.Models;
using Models.Models.InventoryItemModel;
using Models.Models.InventoryModel;
using Models.Models.InventorySlotModel;

namespace Game.Battle.Inventory;

public class TraderItemMoveContext : IInventoryItemMoveContext, IItemMoveContext
{
	public IInventorySlotModel Slot { get; }

	public BuyItemSlotModel BuyItemSlotModel { get; }

	public TraderInventoryModel TraderInventory { get; }

	public IInventoryModel Inventory { get; }

	public int EntityId { get; }

	public IInventoryItemModel ItemModel => null;

	public IRevealContainerModel RevealContainerModel => null;

	public bool Revealed => false;

	public int Count => 0;

	public int Ammo => 0;

	public int Durability => 0;

	public int CumulativePoints => 0;

	public TraderItemMoveContext(TraderInventoryModel inventory, IInventorySlotModel slot)
	{
	}

	public int GetBuyCount(bool alwaysFullStack)
	{
		return 0;
	}
}
