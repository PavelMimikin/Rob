using Framework.Replication.Data;
using Framework.Replication.Data.Primitive;

namespace Models.Data;

public class ImprisonmentYearsDailyLimitData : CompositeData
{
	public IPrimitiveData<long> Ts { get; }

	public IPrimitiveData<int> Amount { get; }
}
