using System.Runtime.CompilerServices;
using Models.References;
using Models.References.Inventory;

namespace Models.Messages.Inventory.Take
{
	public class InventoryTakeCommand
	{
		[CompilerGenerated]
		private readonly int _003CEntityIdIndex_003Ek__BackingField;

		[CompilerGenerated]
		private readonly InventoryTakeCommandTypeDescription _003CType_003Ek__BackingField;

		[CompilerGenerated]
		private readonly InventorySlotDescription _003CFromSlot_003Ek__BackingField;

		[CompilerGenerated]
		private readonly int _003CToSlotIndex_003Ek__BackingField;

		[CompilerGenerated]
		private readonly int _003CCount_003Ek__BackingField;

		public int EntityIdIndex
		{
			[CompilerGenerated]
			get
			{
				return _003CEntityIdIndex_003Ek__BackingField;
			}
		}

		public InventoryTakeCommandTypeDescription Type
		{
			[CompilerGenerated]
			get
			{
				return _003CType_003Ek__BackingField;
			}
		}

		public InventorySlotDescription FromSlot
		{
			[CompilerGenerated]
			get
			{
				return _003CFromSlot_003Ek__BackingField;
			}
		}

		public int ToSlotIndex
		{
			[CompilerGenerated]
			get
			{
				return _003CToSlotIndex_003Ek__BackingField;
			}
		}

		public int Count
		{
			[CompilerGenerated]
			get
			{
				return _003CCount_003Ek__BackingField;
			}
		}

		public InventoryTakeCommand(int entityIdIndex, InventoryTakeCommandTypeDescription type, InventorySlotDescription fromSlot, int toSlotIndex, int count)
		{
		}
	}
}
