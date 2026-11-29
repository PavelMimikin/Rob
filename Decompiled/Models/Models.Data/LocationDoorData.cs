using Framework.Replication.Data;
using Framework.Replication.Data.Dictionary;
using Framework.Replication.Data.Primitive;
using Framework.Replication.Data.ReferenceMap;
using Models.References.Container;
using Models.References.Door;

namespace Models.Data;

public class LocationDoorData : CompositeData
{
	public IPrimitiveData<DoorStateDescription> State { get; }

	public IPrimitiveData<UnlockStateDescription> UnlockState { get; }

	public IPrimitiveData<long> LastStateChangeTs { get; }

	public ReferenceMapData<DoorBreakableColliderDescription, IPrimitiveData<bool>> BreakableCollidersBroken { get; }

	public DictionaryData<int, BreakableColliderHitData> BreakableCollidersHits { get; }

	public LocationDoorData(DoorDescription description)
	{
	}
}
