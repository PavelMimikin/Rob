using Framework.Ecs.Message;
using Framework.Replication.Data.Primitive;
using Models.References.Inventory;

namespace Models.Messages.Inventory
{
	public class CheatFillExternalInventoryMessage : Message
	{
		private readonly IPrimitiveData<int> _externalInventoryEntityId;

		private readonly IPrimitiveData<InventoryItemDescription> _item;

		public int ExternalInventoryEntityId
		{
			get
			{
				return 0;
			}
		}

		public InventoryItemDescription Item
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

		public CheatFillExternalInventoryMessage(int externalInventoryEntityId, InventoryItemDescription item)
		{
		}

		public CheatFillExternalInventoryMessage()
		{
		}
	}
}
