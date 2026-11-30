using Framework.Replication.Enum;
using Models.References;
using Models.References.Inventory;

namespace Models.Messages.Settlement
{
	public class GarageSwapPlotCarWithInventoryMessage : GarageSwapPlotVehicleWithInventoryMessage<PlotCarSlotDescription>
	{
		public override string Type
		{
			get
			{
				return null;
			}
		}

		public GarageSwapPlotCarWithInventoryMessage(int entityId, PlotCarSlotDescription vehicleSlot, InventorySlotDescription fromInventorySlot, InventorySlotDescription toInventorySlot)
			: base((ReadOnlyEnum<PlotCarSlotDescription>)null, 0, (PlotCarSlotDescription)null, (InventorySlotDescription)null, (InventorySlotDescription)null)
		{
		}

		public GarageSwapPlotCarWithInventoryMessage()
			: base((ReadOnlyEnum<PlotCarSlotDescription>)null, 0, (PlotCarSlotDescription)null, (InventorySlotDescription)null, (InventorySlotDescription)null)
		{
		}
	}
}
