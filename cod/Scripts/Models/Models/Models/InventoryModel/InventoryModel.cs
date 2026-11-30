using System.Runtime.CompilerServices;
using Models.Data;
using Models.Models.InventorySlotModel;
using Models.Models.InventorySlotsModel;
using Models.References.Inventory;

namespace Models.Models.InventoryModel
{
	public abstract class InventoryModel : IInventoryModel
	{
		[CompilerGenerated]
		private readonly InventoryCellsSizeDescription _003CDescription_003Ek__BackingField;

		[CompilerGenerated]
		private readonly IInventorySlotsModel _003CSlots_003Ek__BackingField;

		public InventoryCellsSizeDescription Description
		{
			[CompilerGenerated]
			get
			{
				return _003CDescription_003Ek__BackingField;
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

		public abstract int LinesCount { get; }

		public virtual int TakeOnlyLinesCount
		{
			get
			{
				return 0;
			}
		}

		protected InventoryModel(InventoryData data, InventoryCellsSizeDescription inventoryCellsSizeDescription)
		{
		}

		public bool TryGetSlot(InventorySlotDescription slot, out IInventorySlotModel slotModel)
		{
			slotModel = null;
			return false;
		}
	}
}
