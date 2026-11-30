using Framework.Replication.Enum;
using Models.References;
using Models.References.Inventory;

namespace Models.Messages.Settlement
{
	public class GarageRemoveCarMessage : GarageVehicleInventoryMessage<PlotCarSlotDescription>
	{
		public override string Type
		{
			get
			{
				return null;
			}
		}

		public GarageRemoveCarMessage(int entityId, InventorySlotDescription inventorySlotDescription, PlotCarSlotDescription slotDescription)
			: base((ReadOnlyEnum<PlotCarSlotDescription>)null, 0, (InventorySlotDescription)null, (PlotCarSlotDescription)null)
		{
		}

		public GarageRemoveCarMessage()
			: base((ReadOnlyEnum<PlotCarSlotDescription>)null, 0, (InventorySlotDescription)null, (PlotCarSlotDescription)null)
		{
		}
	}
}
