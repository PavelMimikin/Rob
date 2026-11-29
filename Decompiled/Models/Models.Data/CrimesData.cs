using Framework.Replication.Data;
using Framework.Replication.Data.Primitive;

namespace Models.Data;

public class CrimesData : CompositeData
{
	public IPrimitiveData<int> KillsCount { get; }

	public IPrimitiveData<int> ExchangedCargoCount { get; }
}
