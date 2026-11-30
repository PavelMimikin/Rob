using System.Runtime.CompilerServices;
using Models.Data;
using Models.Models.InventoryItemModel;
using Models.Models.InventoryStackModel;
using Models.References.Inventory;

namespace Models.Models.PocketSlotModel
{
	public class PocketSlotModel : IPocketSlotModel
	{
		[CompilerGenerated]
		private readonly PocketSlotDescription _003CDescription_003Ek__BackingField;

		[CompilerGenerated]
		private readonly IInventoryItemModel _003CItemModel_003Ek__BackingField;

		[CompilerGenerated]
		private readonly IInventoryStackModel _003CStackModel_003Ek__BackingField;

		public PocketSlotDescription Description
		{
			[CompilerGenerated]
			get
			{
				return _003CDescription_003Ek__BackingField;
			}
		}

		public IInventoryItemModel ItemModel
		{
			[CompilerGenerated]
			get
			{
				return _003CItemModel_003Ek__BackingField;
			}
		}

		public IInventoryStackModel StackModel
		{
			[CompilerGenerated]
			get
			{
				return _003CStackModel_003Ek__BackingField;
			}
		}

		public PocketSlotModel(PocketSlotData data, PocketSlotDescription description)
		{
		}

		public void Set(InventoryItemDescription item, int count)
		{
		}

		public void Unset()
		{
		}
	}
}
