using Framework.Replication.Enum;
using Models.References;
using Models.References.Inventory;

namespace Models.Messages.Settlement
{
	public class GarageRemoveHelicopterMessage : GarageVehicleInventoryMessage<PlotHelicopterSlotDescription>
	{
		public override string Type
		{
			get
			{
				return null;
			}
		}

		public GarageRemoveHelicopterMessage(int entityId, InventorySlotDescription inventorySlotDescription, PlotHelicopterSlotDescription slotDescription)
			: base((ReadOnlyEnum<PlotHelicopterSlotDescription>)null, 0, (InventorySlotDescription)null, (PlotHelicopterSlotDescription)null)
		{
		}

		public GarageRemoveHelicopterMessage()
			: base((ReadOnlyEnum<PlotHelicopterSlotDescription>)null, 0, (InventorySlotDescription)null, (PlotHelicopterSlotDescription)null)
		{
		}
	}
}
