using Framework.Replication.Enum;
using Models.References;
using Models.References.Inventory;

namespace Models.Messages.Settlement
{
	public class GarageSwapPlotHelicopterWithInventoryMessage : GarageSwapPlotVehicleWithInventoryMessage<PlotHelicopterSlotDescription>
	{
		public override string Type
		{
			get
			{
				return null;
			}
		}

		public GarageSwapPlotHelicopterWithInventoryMessage(int entityId, PlotHelicopterSlotDescription vehicleSlot, InventorySlotDescription fromInventorySlot, InventorySlotDescription toInventorySlot)
			: base((ReadOnlyEnum<PlotHelicopterSlotDescription>)null, 0, (PlotHelicopterSlotDescription)null, (InventorySlotDescription)null, (InventorySlotDescription)null)
		{
		}

		public GarageSwapPlotHelicopterWithInventoryMessage()
			: base((ReadOnlyEnum<PlotHelicopterSlotDescription>)null, 0, (PlotHelicopterSlotDescription)null, (InventorySlotDescription)null, (InventorySlotDescription)null)
		{
		}
	}
}
