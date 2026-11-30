using Framework.Replication.Data.Primitive;

namespace Models.Models.ImprisonmentYears
{
	public class ImprisonmentYearsModel
	{
		private readonly IPrimitiveData<int> _value;

		public int Value
		{
			get
			{
				return 0;
			}
		}

		public ImprisonmentYearsModel(IPrimitiveData<int> value)
		{
		}

		public void Inc(int amount)
		{
		}

		public void Set(int value)
		{
		}

		public void Clear()
		{
		}
	}
}
