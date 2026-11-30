using Framework.Replication.Data.Primitive;
using Models.References.Inventory;

namespace Models.Messages.Inventory.Sell
{
	public class PocketSellItemMessage : SellItemMessage
	{
		private readonly IPrimitiveData<int> _entityId;

		private readonly IPrimitiveData<PocketSlotDescription> _slot;

		public override int TraderEntityId
		{
			get
			{
				return 0;
			}
		}

		public PocketSlotDescription Slot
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

		public PocketSellItemMessage(int entityId, PocketSlotDescription slot)
		{
		}

		public PocketSellItemMessage()
		{
		}
	}
}
