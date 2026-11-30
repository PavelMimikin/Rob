using Framework.Replication.Data.Primitive;

namespace Models.Models.AmmoModel
{
	public class AmmoModel : IAmmoModel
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

		public AmmoModel(IPrimitiveData<int> data)
		{
		}
	}
}
