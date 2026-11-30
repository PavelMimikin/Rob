using Framework.Replication.Data.Primitive;

namespace Models.Models.BattleEOS
{
	public class BattleEOSModel
	{
		private readonly IPrimitiveData<bool> _isRequesting;

		private readonly IPrimitiveData<long> _updateRoomTokenCooldownEndTs;

		private readonly IPrimitiveData<string> _clientBaseUrl;

		private readonly IPrimitiveData<string> _roomToken;

		public bool IsRequesting
		{
			get
			{
				return false;
			}
			set
			{
			}
		}

		public long UpdateRoomTokenCooldownEndTs
		{
			get
			{
				return 0L;
			}
			set
			{
			}
		}

		public string ClientBaseUrl
		{
			get
			{
				return null;
			}
			set
			{
			}
		}

		public string RoomToken
		{
			get
			{
				return null;
			}
			set
			{
			}
		}

		public BattleEOSModel(IPrimitiveData<bool> isRequesting, IPrimitiveData<long> updateRoomTokenCooldownEndTs, IPrimitiveData<string> clientBaseUrl, IPrimitiveData<string> roomToken)
		{
		}
	}
}
