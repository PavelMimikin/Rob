using Framework.Replication.Data.Primitive;

namespace Models.Models.InventoryStackModel
{
	public class PocketSlotStackModel : IInventoryStackModel
	{
		private readonly IPrimitiveData<int> _data;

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

		public PocketSlotStackModel(IPrimitiveData<int> data)
		{
		}
	}
}
