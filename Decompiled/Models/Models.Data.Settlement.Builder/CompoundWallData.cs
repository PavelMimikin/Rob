using Framework.Replication.Data;
using Framework.Replication.Data.Primitive;
using Framework.Replication.Data.ReferenceMap;
using Models.References.Door;

namespace Models.Data.Settlement.Builder;

public class CompoundWallData : CompositeData
{
	public IPrimitiveData<bool> IsBlockingColliderActive { get; }

	public ReferenceMapData<CompoundWallDoorSlotDescription, BuilderDoorData> Doors { get; }

	public TimestampData RaidLockTs { get; }

	public BoolData IsRaided { get; }

	public BoolData IsDefenseBlockSlotsEmpty { get; }

	public CompoundWallData(DatabaseCompoundWallData data)
	{
	}
}
