using Models.Data;

namespace Models.Models.DurabilityModel
{
	public class InventorySlotDurabilityModel : IDurabilityModel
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

		public InventorySlotDurabilityModel(InventorySlotData data)
		{
		}
	}
}
