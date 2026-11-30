using Models.Data;
using Models.Models.InventoryItemModel;

namespace Models.Models.AmmoModel
{
	public class InventorySlotAmmoModel : IAmmoModel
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

		public InventorySlotAmmoModel(InventorySlotData data, IInventoryItemModel itemModel)
		{
		}
	}
}
