using Framework.Replication.Enum;
using Models.References.Inventory;

namespace Models.Messages.Inventory.Unset
{
	public class FromPocketUnsetMessage : InventoryUnsetMessage<PocketSlotDescription>
	{
		public override string Type
		{
			get
			{
				return null;
			}
		}

		public FromPocketUnsetMessage(PocketSlotDescription slot)
			: base((ReadOnlyEnum<PocketSlotDescription>)null, (PocketSlotDescription)null)
		{
		}

		public FromPocketUnsetMessage()
			: base((ReadOnlyEnum<PocketSlotDescription>)null, (PocketSlotDescription)null)
		{
		}
	}
}
