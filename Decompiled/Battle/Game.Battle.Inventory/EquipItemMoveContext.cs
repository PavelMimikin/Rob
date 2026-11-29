using Game.Global.Inventory.Reveal.Models;
using Models.Models.EquipAmmoModel;
using Models.Models.EquipSlotModel;
using Models.Models.InventoryItemModel;
using Models.References.Inventory;

namespace Game.Battle.Inventory;

public class EquipItemMoveContext : IItemMoveContext
{
	public IEquipAmmoModel AmmoModel { get; }

	public IEquipSlotModel Slot { get; }

	public InventorySlotDescription EmptyInventorySlotDescription { get; }

	public IInventoryItemModel ItemModel => null;

	public IRevealContainerModel RevealContainerModel => null;

	public bool Revealed => false;

	public int Count => 0;

	public int Ammo => 0;

	public int Durability => 0;

	public int CumulativePoints => 0;

	public EquipItemMoveContext(IEquipAmmoModel ammoModel, IEquipSlotModel slot)
	{
	}

	public EquipItemMoveContext(IEquipAmmoModel ammoModel, IEquipSlotModel slot, InventorySlotDescription emptyInventorySlotDescription)
	{
	}
}
