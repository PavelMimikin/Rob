using Framework.Replication.Data;
using Framework.Replication.Data.Primitive;
using Models.References;
using Models.References.Realm;

namespace Models.Data;

public class OwnedSettlementData : CompositeData
{
	public IPrimitiveData<SectorDescription> Sector { get; }

	public IPrimitiveData<SettlementDescription> Settlement { get; }

	public IPrimitiveData<long> TaxStartTs { get; }
}
