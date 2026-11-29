using Framework.Replication.Data;
using Framework.Replication.Data.Primitive;

namespace Models.Data.Settlement;

public class ClanBonusData : CompositeData
{
	public IPrimitiveData<float> LaunderingDirtyCashPerPeriodModifier { get; }
}
