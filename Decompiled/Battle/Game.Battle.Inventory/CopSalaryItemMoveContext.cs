using Game.Global.Inventory.Reveal.Models;
using Models.Models.InventoryItemModel;
using Models.Models.InventoryModel;
using Models.Models.InventorySlotModel;

namespace Game.Battle.Inventory;

public class CopSalaryItemMoveContext : IInventoryItemMoveContext, IItemMoveContext
{
	public int EntityId { get; }

	public IInventoryModel Inventory { get; }

	public IInventorySlotModel Slot { get; }

	public IInventoryItemModel ItemModel => null;

	public IRevealContainerModel RevealContainerModel { get; }

	public bool Revealed => false;

	public int Count => 0;

	public int Ammo => 0;

	public int Durability => 0;

	public int CumulativePoints => 0;

	public CopSalaryItemMoveContext(int entityId, IRevealContainerModel revealContainerModel, IInventoryModel inventory, IInventorySlotModel slot)
	{
	}
}
