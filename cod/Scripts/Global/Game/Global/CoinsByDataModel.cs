using Framework.Replication.Data.Primitive;

namespace Game.Global
{
	public class CoinsByDataModel : ICoinsReadonlyModel
	{
		private readonly IPrimitiveData<int> _coinsData;

		public int Value
		{
			get
			{
				return 0;
			}
		}

		public CoinsByDataModel(IPrimitiveData<int> coinsData)
		{
		}
	}
}
