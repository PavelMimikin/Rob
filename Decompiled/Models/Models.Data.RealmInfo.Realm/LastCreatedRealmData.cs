using Framework.Replication.Data;
using Framework.Replication.Data.Primitive;
using Models.Data.Realm;
using Models.Models.Realm;

namespace Models.Data.RealmInfo.Realm;

public class LastCreatedRealmData : CompositeData
{
	public IPrimitiveData<int> Id { get; }

	public RealmNameData Name { get; }

	public IPrimitiveData<long> StartTs { get; }

	public IPrimitiveData<RealmVersion> Version { get; }
}
