using Framework.Ecs.Message;
using Framework.Replication.Data.Primitive;
using Models.Data;
using Models.References.Collection;

namespace Models.Messages.Settlement
{
	public abstract class SettlementCollectionAddItemMessage : Message
	{
		private readonly IPrimitiveData<CollectionItemSlotDescription> _collectionSlot;

		private readonly BattleEntityIdData _entityId;

		private readonly IPrimitiveData<CollectionTableSlotDescription> _collectionTableSlot;

		public CollectionItemSlotDescription CollectionItemSlotDescription
		{
			get
			{
				return null;
			}
		}

		public int EntityId
		{
			get
			{
				return 0;
			}
		}

		public CollectionTableSlotDescription CollectionTableSlotDescription
		{
			get
			{
				return null;
			}
		}

		protected SettlementCollectionAddItemMessage(int entityId, CollectionTableSlotDescription collectionItemTableSlotDescription, CollectionItemSlotDescription itemSlot)
		{
		}

		protected SettlementCollectionAddItemMessage()
		{
		}
	}
}
