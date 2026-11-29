using Framework.Replication.Data;
using Framework.Replication.Data.Primitive;

namespace Models.Data;

public class RegionConnectionData : CompositeData
{
	public IPrimitiveData<string> Host { get; }

	public IPrimitiveData<int> Port { get; }

	public IPrimitiveData<string> Token { get; }
}
