using Framework.Ecs.Message;
using Framework.Replication.Data.Primitive;
using Models.References.Inventory;

namespace Models.Messages.Builder
{
	public class FromBuilderToInventoryMessage : Message
	{
		private readonly IPrimitiveData<int> _entityId;

		private readonly IPrimitiveData<InventorySlotDescription> _slot;

		public int EntityId
		{
			get
			{
				return 0;
			}
		}

		public InventorySlotDescription InventorySlotDescription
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

		public FromBuilderToInventoryMessage(int entityId, InventorySlotDescription slot)
		{
		}

		public FromBuilderToInventoryMessage()
		{
		}
	}
}
