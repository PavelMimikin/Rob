using Framework.Replication.Data.Primitive;

namespace Models.Models.CrimeCounter
{
	public class CrimeCounterModel
	{
		private readonly IPrimitiveData<int> _data;

		private readonly int _maxValue;

		public int Value
		{
			get
			{
				return 0;
			}
		}

		public CrimeCounterModel(IPrimitiveData<int> data, int maxValue)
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
