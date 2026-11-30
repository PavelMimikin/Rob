using System;
using System.Runtime.CompilerServices;
using Models.References.Inventory;
using References.Attributes;

namespace Models.References.Collection
{
	[BinarySerializable]
	public struct CollectionRequiredItem
	{
		[CompilerGenerated]
		private readonly int _003CCount_003Ek__BackingField;

		[CompilerGenerated]
		private readonly Func<InventoryItemDescription> _003CItemDescriptionFunc_003Ek__BackingField;

		[CompilerGenerated]
		private readonly int _003CSlotIndex_003Ek__BackingField;

		public InventoryItemDescription ItemDescription
		{
			get
			{
				return null;
			}
		}

		public int Count
		{
			[IsReadOnly]
			[CompilerGenerated]
			get
			{
				return _003CCount_003Ek__BackingField;
			}
		}

		public InventorySlotDescription Slot
		{
			get
			{
				return null;
			}
		}

		public Func<InventoryItemDescription> ItemDescriptionFunc
		{
			[IsReadOnly]
			[CompilerGenerated]
			get
			{
				return _003CItemDescriptionFunc_003Ek__BackingField;
			}
		}

		public int SlotIndex
		{
			[IsReadOnly]
			[CompilerGenerated]
			get
			{
				return _003CSlotIndex_003Ek__BackingField;
			}
		}

		public CollectionRequiredItem(Func<InventoryItemDescription> itemDescriptionFunc, int count, int slotIndex)
		{
			_003CCount_003Ek__BackingField = 0;
			_003CItemDescriptionFunc_003Ek__BackingField = null;
			_003CSlotIndex_003Ek__BackingField = 0;
		}
	}
}
