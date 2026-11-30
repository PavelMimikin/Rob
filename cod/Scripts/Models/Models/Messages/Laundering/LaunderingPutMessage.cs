using Framework.Ecs.Message;
using Framework.Replication.Data.Primitive;
using Models.References.Inventory;

namespace Models.Messages.Laundering
{
	public class LaunderingPutMessage : Message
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

		public InventorySlotDescription Slot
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

		public LaunderingPutMessage(int entityId, InventorySlotDescription slot)
		{
		}

		public LaunderingPutMessage()
		{
		}
	}
}
