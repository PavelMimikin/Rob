using Framework.Replication.Data;
using Framework.Replication.Data.Dictionary;
using Framework.Replication.Data.Primitive;

namespace Models.Data;

public class ReportsData : CompositeData
{
	public IPrimitiveData<long> SendReportExpiringResourceTs { get; }

	public IPrimitiveData<int> SendReportExpiringResourceAmount { get; }

	public DictionaryData<long, IPrimitiveData<long>> ReportedPlayers { get; }

	public DictionaryData<int, IPrimitiveData<long>> ReportedSettlementNames { get; }
}
