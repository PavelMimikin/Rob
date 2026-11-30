using Framework.Replication.Data.Primitive;
using Models.References.Collection;
using Models.References.Inventory;

namespace Models.Messages.Settlement
{
	public class SettlementCollectionPocketAddItemMessage : SettlementCollectionAddItemMessage
	{
		private readonly IPrimitiveData<PocketSlotDescription> _pocketSlot;

		public override string Type
		{
			get
			{
				return null;
			}
		}

		public PocketSlotDescription PocketSlotDescription
		{
			get
			{
				return null;
			}
		}

		public SettlementCollectionPocketAddItemMessage(int entityId, CollectionTableSlotDescription collectionTableSlotDescription, CollectionItemSlotDescription collectionItemSlotDescription, PocketSlotDescription pocketSlotDescription)
			: base(0, null, null)
		{
		}

		public SettlementCollectionPocketAddItemMessage()
			: base(0, null, null)
		{
		}
	}
}
