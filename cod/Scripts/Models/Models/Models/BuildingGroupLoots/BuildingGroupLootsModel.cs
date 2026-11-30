using System.Collections.Generic;
using Models.Models.BuildingGroupLoot;
using Models.References.Container;
using Models.References.LootNode;

namespace Models.Models.BuildingGroupLoots
{
	public class BuildingGroupLootsModel
	{
		private readonly Dictionary<LocationContainerDescription, List<BuildingGroupLootModel>> _containersGroups;

		private readonly Dictionary<LocationLootNodeDescription, List<BuildingGroupLootModel>> _lootNodesGroups;

		private readonly List<BuildingGroupLootModel> _groups;

		public BuildingGroupLootsModel(IReadOnlyList<LocationBuildingGroupLootDescription> groupLoots)
		{
		}

		public IEnumerable<BuildingGroupLootModel> GetAssociatedGroups(LocationContainerDescription container)
		{
			return null;
		}

		public IEnumerable<BuildingGroupLootModel> GetAssociatedGroups(LocationLootNodeDescription lootNode)
		{
			return null;
		}

		public void Reset()
		{
		}
	}
}
