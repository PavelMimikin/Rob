using Framework.Replication.Enum;
using Models.References.Inventory;

namespace Models.Messages.Inventory.Unset
{
	public class FromEquipUnsetMessage : InventoryUnsetMessage<EquipSlotDescription>
	{
		public override string Type
		{
			get
			{
				return null;
			}
		}

		public FromEquipUnsetMessage(EquipSlotDescription slot)
			: base((ReadOnlyEnum<EquipSlotDescription>)null, (EquipSlotDescription)null)
		{
		}

		public FromEquipUnsetMessage()
			: base((ReadOnlyEnum<EquipSlotDescription>)null, (EquipSlotDescription)null)
		{
		}
	}
}
