using Framework.Ecs.Message;
using Framework.Replication.Data.Primitive;
using Models.References.Inventory;

namespace Models.Messages.Builder
{
	public class CheckSpawnLootOnSwapBuilderWithInventoryMessage : Message
	{
		private readonly IPrimitiveData<int> _entityId;

		private readonly IPrimitiveData<InventorySlotDescription> _inventorySlot;

		public int EntityId
		{
			get
			{
				return 0;
			}
		}

		public InventorySlotDescription InventorySlot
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

		public CheckSpawnLootOnSwapBuilderWithInventoryMessage(int entityId, InventorySlotDescription inventorySlot)
		{
		}

		public CheckSpawnLootOnSwapBuilderWithInventoryMessage()
		{
		}
	}
}
