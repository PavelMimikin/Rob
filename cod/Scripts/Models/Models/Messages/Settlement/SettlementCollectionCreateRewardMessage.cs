using Framework.Ecs.Message;
using Framework.Replication.Data.Primitive;
using Models.Data;
using Models.References.Collection;

namespace Models.Messages.Settlement
{
	public class SettlementCollectionCreateRewardMessage : Message
	{
		private readonly BattleEntityIdData _entityId;

		private readonly IPrimitiveData<CollectionTableSlotDescription> _collectionTableSlot;

		public int EntityId
		{
			get
			{
				return 0;
			}
		}

		public CollectionTableSlotDescription SlotDescription
		{
			get
			{
				return null;
			}
		}

		public override string Type
		{
			get
			{
				return null;
			}
		}

		public SettlementCollectionCreateRewardMessage(int entityId, CollectionTableSlotDescription slotDescription)
		{
		}

		public SettlementCollectionCreateRewardMessage()
		{
		}
	}
}
