using Framework.Replication.Data;
using Framework.Replication.Data.Primitive;
using Models.Models.Realm;

namespace Models.Data;

public class RealmImprisonmentYearsData : CompositeData
{
	public IPrimitiveData<int> Years { get; }

	public IPrimitiveData<long> RealmStartTs { get; }

	public IPrimitiveData<RealmVersion> RealmVersion { get; }
}
