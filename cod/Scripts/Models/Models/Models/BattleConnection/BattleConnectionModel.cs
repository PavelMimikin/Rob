using Framework.Replication.Data.Primitive;
using Models.Data;

namespace Models.Models.BattleConnection
{
	public class BattleConnectionModel
	{
		private const int _defaultEntityId = -1;

		private readonly IPrimitiveData<byte[]> _sessionGuid;

		private readonly IPrimitiveData<string> _host;

		private readonly IPrimitiveData<int> _port;

		private readonly IPrimitiveData<string> _token;

		private readonly IPrimitiveData<int> _entityId;

		public byte[] SessionGuid
		{
			get
			{
				return null;
			}
		}

		public string Host
		{
			get
			{
				return null;
			}
		}

		public int Port
		{
			get
			{
				return 0;
			}
		}

		public string Token
		{
			get
			{
				return null;
			}
		}

		public int EntityId
		{
			get
			{
				return 0;
			}
			set
			{
			}
		}

		public bool HasEntityId
		{
			get
			{
				return false;
			}
		}

		public BattleConnectionModel(BattleConnectionData data)
		{
		}

		public void SetConnectionParams(byte[] sessionGuid, string host, int port, string token)
		{
		}

		public void Unset()
		{
		}
	}
}
