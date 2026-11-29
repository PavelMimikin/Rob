using Framework.Replication.Data;
using Framework.Replication.Data.Primitive;

namespace Models.Data.Settlement.Loot;

public class BuildingLootData : CompositeData
{
	public IPrimitiveData<long> RemoveTs { get; }

	public IPrimitiveData<bool> HasCargo { get; }

	public BuildingLootData(DatabaseBuilderLootData data)
	{
	}
}
