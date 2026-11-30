using Models.Data;
using Models.Models.InventoryItemModel;

namespace Models.Models.InventoryStackModel
{
	public class InventorySlotStackModel : IInventoryStackModel
	{
		private readonly InventorySlotData _data;

		private readonly IInventoryItemModel _itemModel;

		public int Value
		{
			get
			{
				return 0;
			}
			set
			{
			}
		}

		public InventorySlotStackModel(InventorySlotData data, IInventoryItemModel itemModel)
		{
		}
	}
}
