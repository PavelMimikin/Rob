using Framework.Replication.Enum;
using Models.References;
using Models.References.Inventory;

namespace Models.Messages.Settlement
{
	public class GarageAddHelicopterMessage : GarageVehicleInventoryMessage<PlotHelicopterSlotDescription>
	{
		public override string Type
		{
			get
			{
				return null;
			}
		}

		public GarageAddHelicopterMessage(int entityId, InventorySlotDescription inventorySlotDescription, PlotHelicopterSlotDescription slotDescription)
			: base((ReadOnlyEnum<PlotHelicopterSlotDescription>)null, 0, (InventorySlotDescription)null, (PlotHelicopterSlotDescription)null)
		{
		}

		public GarageAddHelicopterMessage()
			: base((ReadOnlyEnum<PlotHelicopterSlotDescription>)null, 0, (InventorySlotDescription)null, (PlotHelicopterSlotDescription)null)
		{
		}
	}
}
