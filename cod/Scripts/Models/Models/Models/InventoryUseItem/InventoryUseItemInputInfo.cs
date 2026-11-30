using System.Runtime.CompilerServices;
using Models.References.Inventory;

namespace Models.Models.InventoryUseItem
{
	public class InventoryUseItemInputInfo
	{
		[CompilerGenerated]
		private readonly ItemActionTypeDescription _003CItemActionType_003Ek__BackingField;

		[CompilerGenerated]
		private readonly InventorySlotDescription _003CSourceInventorySlot_003Ek__BackingField;

		[CompilerGenerated]
		private readonly PocketSlotDescription _003CSourcePocketSlot_003Ek__BackingField;

		[CompilerGenerated]
		private readonly InventorySlotDescription _003CTargetInventorySlot_003Ek__BackingField;

		[CompilerGenerated]
		private readonly EquipSlotDescription _003CTargetEquipSlot_003Ek__BackingField;

		public ItemActionTypeDescription ItemActionType
		{
			[CompilerGenerated]
			get
			{
				return _003CItemActionType_003Ek__BackingField;
			}
		}

		public InventorySlotDescription SourceInventorySlot
		{
			[CompilerGenerated]
			get
			{
				return _003CSourceInventorySlot_003Ek__BackingField;
			}
		}

		public PocketSlotDescription SourcePocketSlot
		{
			[CompilerGenerated]
			get
			{
				return _003CSourcePocketSlot_003Ek__BackingField;
			}
		}

		public InventorySlotDescription TargetInventorySlot
		{
			[CompilerGenerated]
			get
			{
				return _003CTargetInventorySlot_003Ek__BackingField;
			}
		}

		public EquipSlotDescription TargetEquipSlot
		{
			[CompilerGenerated]
			get
			{
				return _003CTargetEquipSlot_003Ek__BackingField;
			}
		}

		public InventoryUseItemInputInfo(ItemActionTypeDescription itemActionType, InventorySlotDescription sourceInventorySlot, PocketSlotDescription sourcePocketSlot, InventorySlotDescription targetInventorySlot, EquipSlotDescription targetEquipSlot)
		{
		}
	}
}
