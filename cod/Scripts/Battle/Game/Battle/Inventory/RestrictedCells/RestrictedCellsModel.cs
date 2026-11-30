using System.Collections.Generic;
using System.Runtime.CompilerServices;
using Models.Models.EquipSlotModel;
using Models.Models.InventorySlotModel;
using Models.Models.PocketSlotModel;
using Models.Utils.Collections;

namespace Game.Battle.Inventory.RestrictedCells
{
	public class RestrictedCellsModel
	{
		private readonly Dictionary<IInventorySlotModel, bool> _inventoryRestrictedSlots;

		private readonly Dictionary<IEquipSlotModel, bool> _equipRestrictedSlots;

		private readonly Dictionary<IPocketSlotModel, bool> _pocketRestrictedSlots;

		[CompilerGenerated]
		private readonly ReadOnlyDictionaryNonAlloc<IInventorySlotModel, bool> _003CInventoryRestrictedSlots_003Ek__BackingField;

		[CompilerGenerated]
		private readonly ReadOnlyDictionaryNonAlloc<IEquipSlotModel, bool> _003CEquipRestrictedSlots_003Ek__BackingField;

		[CompilerGenerated]
		private readonly ReadOnlyDictionaryNonAlloc<IPocketSlotModel, bool> _003CPocketRestrictedSlots_003Ek__BackingField;

		public ReadOnlyDictionaryNonAlloc<IInventorySlotModel, bool> InventoryRestrictedSlots
		{
			[CompilerGenerated]
			get
			{
				return _003CInventoryRestrictedSlots_003Ek__BackingField;
			}
		}

		public ReadOnlyDictionaryNonAlloc<IEquipSlotModel, bool> EquipRestrictedSlots
		{
			[CompilerGenerated]
			get
			{
				return _003CEquipRestrictedSlots_003Ek__BackingField;
			}
		}

		public ReadOnlyDictionaryNonAlloc<IPocketSlotModel, bool> PocketRestrictedSlots
		{
			[CompilerGenerated]
			get
			{
				return _003CPocketRestrictedSlots_003Ek__BackingField;
			}
		}

		public void SetInventorySlot(IInventorySlotModel inventorySlotModel, bool isActive)
		{
		}

		public void SetEquipSlot(IEquipSlotModel inventorySlotModel, bool isActive)
		{
		}

		public void SetPocketSlot(IPocketSlotModel inventorySlotModel, bool isActive)
		{
		}

		public void Clear()
		{
		}

		private void SetSlot<T>(Dictionary<T, bool> dictionary, T inventorySlotModel, bool isActive)
		{
		}
	}
}
