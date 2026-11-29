using System.Collections.Generic;
using Framework.Replication.Data.ReferenceMap;
using Models.Data.Settlement;
using Models.Models.GatherSettlementCollection;
using Models.References.Collection;
using Models.References.Inventory;

namespace Models.Models.GatherSettlementCollections;

public class GatherSettlementCollectionsModel
{
	public Dictionary<CollectionTableSlotDescription, GatherSettlementCollectionModel> Slots { get; }

	public GatherSettlementCollectionsModel(ReferenceMapData<CollectionTableSlotDescription, CollectionTableSlotData> data)
	{
	}

	public bool IsRequiredForCollection(InventoryItemDescription item)
	{
		return false;
	}
}
