using System;
using System.Collections.Generic;
using Framework.Replication.Data.ReferenceMap;
using Framework.Replication.Enum;
using Models.Data;
using Models.Models.LootNode;
using Models.References.LootNode;

namespace Models.Models.LootNodes
{
	public class LootNodesModel
	{
		private readonly Dictionary<LocationLootNodeDescription, LootNodeModel> _models;

		public LootNodeModel this[LocationLootNodeDescription description]
		{
			get
			{
				return null;
			}
		}

		public LootNodesModel(ReferenceMapData<LocationLootNodeDescription, LootNodeData> lootNodesData, ReadOnlyEnum<LocationLootNodeDescription> descriptions)
		{
		}

		public void Reset(System.Random random)
		{
		}
	}
}
