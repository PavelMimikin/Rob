using System.Collections.Generic;
using Framework.Replication.Data.Primitive;
using Framework.Replication.Data.ReferenceMap;
using Models.References.Collection;
using Models.References.Inventory;

namespace Models.Models.GatherSettlementCollection
{
	public class GatherSettlementCollectionModel
	{
		private readonly IPrimitiveData<CollectionDescription> _collection;

		private readonly ReferenceMapData<CollectionItemSlotDescription, IPrimitiveData<int>> _countPerSlot;

		private readonly HashSet<InventoryItemDescription> _requiredItems;

		public CollectionDescription CollectionDescription
		{
			get
			{
				return null;
			}
		}

		public GatherSettlementCollectionModel(IPrimitiveData<CollectionDescription> collection, ReferenceMapData<CollectionItemSlotDescription, IPrimitiveData<int>> countPerSlot)
		{
		}

		public void UpdateCache()
		{
		}

		public bool IsRequiredForCollection(InventoryItemDescription item)
		{
			return false;
		}

		public int GetItemCount(CollectionItemSlotDescription slotDescription)
		{
			return 0;
		}
	}
}
