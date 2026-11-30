using Models.Data;

namespace Models.Models.InventoryStackModel
{
	public class CollectionInventorySlotStackModel : IInventoryStackModel
	{
		private readonly InventorySlotData _data;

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

		public CollectionInventorySlotStackModel(InventorySlotData data)
		{
		}
	}
}
