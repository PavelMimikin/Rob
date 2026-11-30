using System;
using Framework.Replication.Data.ReferenceMap;
using Framework.Replication.Enum;
using Models.References.Building;

namespace Models.Data
{
	public class BuildingsRandomLootObjectItemsData : ReferenceMapData<LocationBuildingDescription, BuildingRandomLootObjectItemsData>
	{
		public BuildingsRandomLootObjectItemsData(ReadOnlyEnum<LocationBuildingDescription> buildings)
			: base((IEnum<LocationBuildingDescription>)null, (Func<LocationBuildingDescription, BuildingRandomLootObjectItemsData>)null)
		{
		}
	}
}
