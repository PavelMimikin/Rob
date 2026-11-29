using Game.Battle.Builder;
using Game.Global.Inventory.Reveal.Models;
using Models.Models.InventoryItemModel;

namespace Game.Battle.Inventory;

public class BuilderItemMoveContext : IItemMoveContext
{
	public readonly BuilderSlotModel SlotModel;

	public int EntityId => 0;

	public IInventoryItemModel ItemModel { get; }

	public IRevealContainerModel RevealContainerModel => null;

	public bool Revealed => false;

	public int Count => 0;

	public int Ammo => 0;

	public int Durability => 0;

	public int CumulativePoints => 0;

	public BuilderItemMoveContext(BuilderSlotModel slotModel)
	{
	}
}
