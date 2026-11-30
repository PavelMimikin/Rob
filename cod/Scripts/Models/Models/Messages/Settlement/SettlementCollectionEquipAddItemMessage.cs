using Framework.Replication.Data.Primitive;
using Models.References.Collection;
using Models.References.Inventory;

namespace Models.Messages.Settlement
{
	public class SettlementCollectionEquipAddItemMessage : SettlementCollectionAddItemMessage
	{
		private readonly IPrimitiveData<EquipSlotDescription> _equipSlot;

		public override string Type
		{
			get
			{
				return null;
			}
		}

		public EquipSlotDescription EquipSlotDescription
		{
			get
			{
				return null;
			}
		}

		public SettlementCollectionEquipAddItemMessage(int entityId, CollectionTableSlotDescription collectionTableSlotDescription, CollectionItemSlotDescription collectionItemSlotDescription, EquipSlotDescription equipSlotDescription)
			: base(0, null, null)
		{
		}

		public SettlementCollectionEquipAddItemMessage()
			: base(0, null, null)
		{
		}
	}
}
