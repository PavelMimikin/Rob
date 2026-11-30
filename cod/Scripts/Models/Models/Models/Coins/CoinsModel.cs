using Framework.Replication.Data.Primitive;

namespace Models.Models.Coins
{
	public class CoinsModel
	{
		private readonly IPrimitiveData<int> _coinsData;

		private readonly int _maxCount;

		public int Value
		{
			get
			{
				return 0;
			}
		}

		public CoinsModel(IPrimitiveData<int> coinsData, int maxCount)
		{
		}

		public void Inc(int count)
		{
		}

		private void Inc(IPrimitiveData<int> data, int count)
		{
		}

		public void Dec(int amount)
		{
		}

		public void Init(int amount)
		{
		}

		public void Clear()
		{
		}
	}
}
