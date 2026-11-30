using Epic.OnlineServices;
using Epic.OnlineServices.Connect;

namespace Game.Global.EpicOnlineServices
{
	public class EosUserToken
	{
		private bool _isSyncedWithServer;

		public IdToken IdToken { get; private set; }

		public ProductUserId ProductUserId
		{
			get
			{
				return null;
			}
		}

		public string ProductUserIdString { get; private set; }

		public string JsonWebToken
		{
			get
			{
				return null;
			}
		}

		public void Set(IdToken idToken)
		{
		}

		public bool IsSyncedWithServer(string serverProductUserId)
		{
			return false;
		}

		public void Confirm()
		{
		}
	}
}
