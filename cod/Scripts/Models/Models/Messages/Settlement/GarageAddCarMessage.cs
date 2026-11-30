using Framework.Replication.Enum;
using Models.References;
using Models.References.Inventory;

namespace Models.Messages.Settlement
{
	public class GarageAddCarMessage : GarageVehicleInventoryMessage<PlotCarSlotDescription>
	{
		public override string Type
		{
			get
			{
				return null;
			}
		}

		public GarageAddCarMessage(int entityId, InventorySlotDescription inventorySlotDescription, PlotCarSlotDescription slotDescription)
			: base((ReadOnlyEnum<PlotCarSlotDescription>)null, 0, (InventorySlotDescription)null, (PlotCarSlotDescription)null)
		{
		}

		public GarageAddCarMessage()
			: base((ReadOnlyEnum<PlotCarSlotDescription>)null, 0, (InventorySlotDescription)null, (PlotCarSlotDescription)null)
		{
		}
	}
}
