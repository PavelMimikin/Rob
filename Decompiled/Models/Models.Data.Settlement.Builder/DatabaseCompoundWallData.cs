using Framework.Replication.Data;
using Framework.Replication.Data.ReferenceMap;
using Models.Data.DefenseBlock;
using Models.Data.Settlement.Doors;
using Models.References.Door;

namespace Models.Data.Settlement.Builder;

public class DatabaseCompoundWallData : CompositeData
{
	public ReferenceMapData<CompoundWallDoorSlotDescription, DatabaseDoorData> Doors { get; }

	public DefenseBlockDatabaseData DefenseBlock { get; }
}
