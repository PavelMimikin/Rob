using System;
using Framework.Replication.Data.ReferenceMap;
using Framework.Replication.Enum;
using Models.References.Building;
using Models.References.LootObject;

namespace Models.Data
{
	public class BuildingRandomLootObjectItemsData : ReferenceMapData<RandomLootObjectDescription, LootObjectItemData>
	{
		public BuildingRandomLootObjectItemsData(LocationBuildingDescription building)
			: base((IEnum<RandomLootObjectDescription>)null, (Func<RandomLootObjectDescription, LootObjectItemData>)null)
		{
		}
	}
}
