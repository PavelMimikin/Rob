using Framework.Replication.Data;
using Framework.Replication.Data.Primitive;
using Models.Data;

namespace Models.Models.RegionConnection;

public class RegionConnectionModel
{
	private readonly IPrimitiveData<string> _host;

	private readonly IPrimitiveData<int> _port;

	private readonly IPrimitiveData<string> _token;

	public string Host => null;

	public int Port => 0;

	public string Token => null;

	public IData Data { get; }

	public RegionConnectionModel(RegionConnectionData data)
	{
	}

	public void Set(string host, int port, string token)
	{
	}

	public void Unset()
	{
	}
}
