using Framework.Replication.Data;
using Framework.Replication.Data.Primitive;
using Framework.Replication.Enum;
using Models.References.Building;

namespace Models.Data;

public class RandomLootObjectItemsData : CompositeData
{
	public IPrimitiveData<bool> IsFilled { get; }

	public BuildingsRandomLootObjectItemsData Buildings { get; }

	public RandomLootObjectItemsData(ReadOnlyEnum<LocationBuildingDescription> buildings)
	{
	}
}
