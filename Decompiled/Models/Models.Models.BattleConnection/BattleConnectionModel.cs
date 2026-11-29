using Framework.Replication.Data.Primitive;
using Models.Data;

namespace Models.Models.BattleConnection;

public class BattleConnectionModel
{
	private const int _defaultEntityId = -1;

	private readonly IPrimitiveData<byte[]> _sessionGuid;

	private readonly IPrimitiveData<string> _host;

	private readonly IPrimitiveData<int> _port;

	private readonly IPrimitiveData<string> _token;

	private readonly IPrimitiveData<int> _entityId;

	public byte[] SessionGuid => null;

	public string Host => null;

	public int Port => 0;

	public string Token => null;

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

	public bool HasEntityId => false;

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
