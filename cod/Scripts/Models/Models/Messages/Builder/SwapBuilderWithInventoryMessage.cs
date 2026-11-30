using Framework.Ecs.Message;
using Framework.Replication.Data.Primitive;
using Models.References.Inventory;

namespace Models.Messages.Builder
{
	public class SwapBuilderWithInventoryMessage : Message
	{
		private readonly IPrimitiveData<int> _entityId;

		private readonly IPrimitiveData<InventorySlotDescription> _fromInventorySlot;

		private readonly IPrimitiveData<InventorySlotDescription> _toInventorySlot;

		public int EntityId
		{
			get
			{
				return 0;
			}
		}

		public InventorySlotDescription FromInventorySlot
		{
			get
			{
				return null;
			}
		}

		public InventorySlotDescription ToInventorySlot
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

		public SwapBuilderWithInventoryMessage(int entityId, InventorySlotDescription fromInventorySlot, InventorySlotDescription toInventorySlot)
		{
		}

		public SwapBuilderWithInventoryMessage()
		{
		}
	}
}
