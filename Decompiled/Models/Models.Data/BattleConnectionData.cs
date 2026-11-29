using Framework.Replication.Data;
using Framework.Replication.Data.Primitive;

namespace Models.Data;

public class BattleConnectionData : CompositeData
{
	public IPrimitiveData<byte[]> SessionGuid { get; }

	public IPrimitiveData<string> Host { get; }

	public IPrimitiveData<int> Port { get; }

	public IPrimitiveData<string> Token { get; }

	public IPrimitiveData<int> EntityId { get; }
}
