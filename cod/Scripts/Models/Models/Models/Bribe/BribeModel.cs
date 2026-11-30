using Framework.Replication.Data.Primitive;

namespace Models.Models.Bribe
{
	public class BribeModel
	{
		private readonly IPrimitiveData<int> _coinsAmount;

		public bool HasOffer
		{
			get
			{
				return false;
			}
		}

		public int CoinsAmount
		{
			get
			{
				return 0;
			}
		}

		public BribeModel(IPrimitiveData<int> coinsAmount)
		{
		}

		public void Increase(int coinsAmount)
		{
		}

		public void Clear()
		{
		}
	}
}
