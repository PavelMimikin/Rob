using Models.References.Inventory;

namespace Models.Models.InventoryUseItem;

public class InventoryUseItemInputInfo
{
	public ItemActionTypeDescription ItemActionType { get; }

	public InventorySlotDescription SourceInventorySlot { get; }

	public PocketSlotDescription SourcePocketSlot { get; }

	public InventorySlotDescription TargetInventorySlot { get; }

	public EquipSlotDescription TargetEquipSlot { get; }

	public InventoryUseItemInputInfo(ItemActionTypeDescription itemActionType, InventorySlotDescription sourceInventorySlot, PocketSlotDescription sourcePocketSlot, InventorySlotDescription targetInventorySlot, EquipSlotDescription targetEquipSlot)
	{
	}
}
