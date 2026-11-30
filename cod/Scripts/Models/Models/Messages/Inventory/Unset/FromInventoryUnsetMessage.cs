using Framework.Replication.Enum;
using Models.References.Inventory;

namespace Models.Messages.Inventory.Unset
{
	public class FromInventoryUnsetMessage : InventoryUnsetMessage<InventorySlotDescription>
	{
		public override string Type
		{
			get
			{
				return null;
			}
		}

		public FromInventoryUnsetMessage(InventorySlotDescription slot)
			: base((ReadOnlyEnum<InventorySlotDescription>)null, (InventorySlotDescription)null)
		{
		}

		public FromInventoryUnsetMessage()
			: base((ReadOnlyEnum<InventorySlotDescription>)null, (InventorySlotDescription)null)
		{
		}
	}
}
