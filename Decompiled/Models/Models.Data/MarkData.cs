using Framework.Replication.Data;
using Framework.Replication.Data.Primitive;

namespace Models.Data;

public abstract class MarkData : CompositeData
{
	public IPrimitiveData<long> Ts { get; }
}
