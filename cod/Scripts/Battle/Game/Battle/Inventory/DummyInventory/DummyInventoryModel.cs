using System.Runtime.CompilerServices;
using Models.Models.InventoryModel;
using Models.Models.InventorySlotModel;
using Models.Models.InventorySlotsModel;
using Models.References.Inventory;

namespace Game.Battle.Inventory.DummyInventory
{
	public class DummyInventoryModel : IInventoryModel
	{
		[CompilerGenerated]
		private readonly IInventorySlotsModel _003CSlots_003Ek__BackingField;

		[CompilerGenerated]
		private readonly GroupsInventoryItemsModel _003CGroups_003Ek__BackingField;

		public InventoryCellsSizeDescription Description { get; private set; }

		public int LinesCount { get; set; }

		public int TakeOnlyLinesCount
		{
			get
			{
				return 0;
			}
		}

		public IInventorySlotsModel Slots
		{
			[CompilerGenerated]
			get
			{
				return _003CSlots_003Ek__BackingField;
			}
		}

		public GroupsInventoryItemsModel Groups
		{
			[CompilerGenerated]
			get
			{
				return _003CGroups_003Ek__BackingField;
			}
		}

		public bool TryGetSlot(InventorySlotDescription slot, out IInventorySlotModel slotModel)
		{
			slotModel = null;
			return false;
		}

		public void Set(IInventoryModel inventory)
		{
		}
	}
}
