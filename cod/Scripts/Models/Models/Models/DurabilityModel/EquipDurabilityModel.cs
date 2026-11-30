using Framework.Replication.Data.Primitive;

namespace Models.Models.DurabilityModel
{
	public class EquipDurabilityModel : IDurabilityModel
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

		public EquipDurabilityModel(IPrimitiveData<int> data)
		{
		}
	}
}
