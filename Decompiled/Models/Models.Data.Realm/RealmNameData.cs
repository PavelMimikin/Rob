using Framework.Replication.Data;
using Framework.Replication.Data.Primitive;

namespace Models.Data.Realm;

public class RealmNameData : CompositeData
{
	public IPrimitiveData<int> FirstWordIndex { get; }

	public IPrimitiveData<int> SecondWordIndex { get; }
}
