using Framework.Replication.Data;
using Framework.Replication.Data.Dictionary;
using Models.Data.DefenseBlock;
using Models.Data.Settlement.Doors;

namespace Models.Data.Settlement;

public class SettlementDatabaseEntitiesData : CompositeData
{
	public DictionaryData<string, DatabaseKinematicObjectsControllerData> KinematicObjectsControllers { get; }

	public DictionaryData<string, DefenseBlockDatabaseData> DefenseBlocks { get; }
}
