using Framework.Replication.Data;
using Framework.Replication.Data.Primitive;

namespace Models.Data;

public class CumulativeChargerData : CompositeData
{
	public IPrimitiveData<bool> ChargeReady { get; }
}
