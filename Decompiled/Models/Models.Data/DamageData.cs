using Framework.Replication.Data;
using Framework.Replication.Data.Dictionary;
using Framework.Replication.Data.Primitive;

namespace Models.Data;

public class DamageData : CompositeData
{
	public IPrimitiveData<long> DamageTickIndex { get; }

	public DictionaryData<int, HitData> Hits { get; }
}
