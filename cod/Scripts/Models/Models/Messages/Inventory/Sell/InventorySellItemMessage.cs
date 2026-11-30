using Framework.Replication.Data.Primitive;
using Models.References.Inventory;

namespace Models.Messages.Inventory.Sell
{
	public class InventorySellItemMessage : SellItemMessage
	{
		private readonly IPrimitiveData<int> _entityId;

		private readonly IPrimitiveData<InventorySlotDescription> _slot;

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

		public override int TraderEntityId
		{
			get
			{
				return 0;
			}
		}

		public InventorySellItemMessage(int entityId, InventorySlotDescription slot)
		{
		}

		public InventorySellItemMessage()
		{
		}
	}
}
