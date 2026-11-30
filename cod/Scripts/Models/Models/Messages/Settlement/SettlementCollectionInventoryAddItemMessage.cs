using Framework.Replication.Data.Primitive;
using Models.References.Collection;
using Models.References.Inventory;

namespace Models.Messages.Settlement
{
	public class SettlementCollectionInventoryAddItemMessage : SettlementCollectionAddItemMessage
	{
		private readonly IPrimitiveData<InventorySlotDescription> _inventorySlot;

		public override string Type
		{
			get
			{
				return null;
			}
		}

		public InventorySlotDescription InventorySlotDescription
		{
			get
			{
				return null;
			}
		}

		public SettlementCollectionInventoryAddItemMessage(int entityId, CollectionTableSlotDescription collectionTableSlotDescription, CollectionItemSlotDescription collectionItemSlotDescription, InventorySlotDescription inventorySlotDescription)
			: base(0, null, null)
		{
		}

		public SettlementCollectionInventoryAddItemMessage()
			: base(0, null, null)
		{
		}
	}
}
