using Framework.Replication.Enum;
using Models.Data;
using Models.References.Inventory;

namespace Models.Messages.Inventory.Unset
{
	public class FromExternalInventoryUnsetMessage : InventoryUnsetMessage<InventorySlotDescription>
	{
		private readonly BattleEntityIdData _entityId;

		public int EntityId
		{
			get
			{
				return 0;
			}
		}

		public override string Type
		{
			get
			{
				return null;
			}
		}

		public FromExternalInventoryUnsetMessage(int entityId, InventorySlotDescription slot)
			: base((ReadOnlyEnum<InventorySlotDescription>)null, (InventorySlotDescription)null)
		{
		}

		public FromExternalInventoryUnsetMessage()
			: base((ReadOnlyEnum<InventorySlotDescription>)null, (InventorySlotDescription)null)
		{
		}

		private void AddProperties()
		{
		}
	}
}
