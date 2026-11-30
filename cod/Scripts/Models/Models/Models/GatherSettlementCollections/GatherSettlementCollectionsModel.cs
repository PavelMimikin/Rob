using System.Collections.Generic;
using System.Runtime.CompilerServices;
using Framework.Replication.Data.ReferenceMap;
using Models.Data.Settlement;
using Models.Models.GatherSettlementCollection;
using Models.References.Collection;
using Models.References.Inventory;

namespace Models.Models.GatherSettlementCollections
{
	public class GatherSettlementCollectionsModel
	{
		[CompilerGenerated]
		private readonly Dictionary<CollectionTableSlotDescription, GatherSettlementCollectionModel> _003CSlots_003Ek__BackingField;

		public Dictionary<CollectionTableSlotDescription, GatherSettlementCollectionModel> Slots
		{
			[CompilerGenerated]
			get
			{
				return _003CSlots_003Ek__BackingField;
			}
		}

		public GatherSettlementCollectionsModel(ReferenceMapData<CollectionTableSlotDescription, CollectionTableSlotData> data)
		{
		}

		public bool IsRequiredForCollection(InventoryItemDescription item)
		{
			return false;
		}
	}
}
