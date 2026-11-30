using Framework.Ecs.Message;
using Framework.Replication.Data.Primitive;
using Models.References.Inventory;

namespace Models.Messages
{
	public class UseConsumableItemMessage : Message
	{
		private readonly IPrimitiveData<int> _inventoryEntityId;

		private readonly IPrimitiveData<InventorySlotDescription> _inventorySlot;

		public int InventoryEntityId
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

		public UseConsumableItemMessage()
		{
		}

		public UseConsumableItemMessage(int inventoryEntityId, InventorySlotDescription inventorySlot)
		{
		}
	}
}
