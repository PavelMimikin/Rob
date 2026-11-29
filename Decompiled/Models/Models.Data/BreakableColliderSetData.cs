using Framework.Replication.Data;
using Framework.Replication.Data.Dictionary;
using Framework.Replication.Data.Primitive;
using Framework.Replication.Data.ReferenceMap;
using Models.References.BreakableCollider;

namespace Models.Data;

public class BreakableColliderSetData : CompositeData
{
	public BreakableColliderSetDescription Description { get; }

	public ReferenceMapData<LocationBreakableColliderDescription, IPrimitiveData<bool>> Broken { get; }

	public DictionaryData<int, BreakableColliderHitData> Hits { get; }

	public BreakableColliderSetData(BreakableColliderSetDescription description)
	{
	}
}
