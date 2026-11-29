using Core;
using Game.Battle.CollectionDialog;
using Game.Global.Inventory.Reveal.Models;
using Models.Models.InventoryItemModel;
using Models.Models.InventoryModel;
using Models.Models.InventorySlotModel;
using Models.References.Collection;
using Models.References.Inventory;

namespace Game.Battle.Inventory;

public class CollectionItemMoveContext : IInventoryItemMoveContext, IItemMoveContext
{
	private readonly EnumValue<CollectionTableSlotDescription> _collectionTableSlot;

	private readonly CollectionInventoryStackModel _collectionInventoryStackModel;

	public int EntityId { get; }

	public IInventoryModel Inventory { get; }

	public IInventorySlotModel Slot { get; }

	public CollectionTableSlotDescription CollectionTableSlotDescription => null;

	public IInventoryItemModel ItemModel => null;

	public IRevealContainerModel RevealContainerModel => null;

	public bool Revealed => false;

	public CollectionItemSlotDescription CollectionSlotDescription => null;

	public int Count => 0;

	public int NeedCount => 0;

	public int Ammo => 0;

	public int Durability => 0;

	public int CumulativePoints => 0;

	public bool IsFull => false;

	public CollectionItemMoveContext(CollectionInventoryModel inventory, InventorySlotDescription slotDescription, EnumValue<CollectionTableSlotDescription> collectionTableSlot)
	{
	}
}
