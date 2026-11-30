using Framework.Replication.Data.Primitive;
using Game.Global.UserInited;

namespace Game.Global
{
	public class UserCryptoCoinsModel : ICoinsReadonlyModel
	{
		private readonly IPrimitiveData<int> _userCoinsData;

		private readonly IPrimitiveData<int> _userRegionCoinsData;

		private readonly IInitedModel _userRegionInitedModel;

		public int Value
		{
			get
			{
				return 0;
			}
		}

		public UserCryptoCoinsModel(IPrimitiveData<int> userCoinsData, IPrimitiveData<int> userRegionCoinsData, IInitedModel userRegionInitedModel)
		{
		}
	}
}
