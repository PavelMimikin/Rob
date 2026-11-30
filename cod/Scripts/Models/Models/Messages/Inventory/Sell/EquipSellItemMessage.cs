using Framework.Replication.Data.Primitive;
using Models.References.Inventory;

namespace Models.Messages.Inventory.Sell
{
	public class EquipSellItemMessage : SellItemMessage
	{
		private readonly IPrimitiveData<int> _entityId;

		private readonly IPrimitiveData<EquipSlotDescription> _slot;

		public override int TraderEntityId
		{
			get
			{
				return 0;
			}
		}

		public EquipSlotDescription Slot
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

		public EquipSellItemMessage(int entityId, EquipSlotDescription slot)
		{
		}

		public EquipSellItemMessage()
		{
		}
	}
}
