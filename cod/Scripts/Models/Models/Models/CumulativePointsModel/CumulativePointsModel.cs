using Models.Data;
using Models.Models.InventoryItemModel;

namespace Models.Models.CumulativePointsModel
{
	public class CumulativePointsModel : ICumulativePointsModel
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

		public CumulativePointsModel(InventorySlotData data, IInventoryItemModel itemModel)
		{
		}
	}
}
