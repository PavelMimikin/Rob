using Framework.Replication.Enum;
using Models.References;

namespace Models.Messages.Settlement
{
	public class GarageSwapCarsMessage : GarageSwapVehiclesMessage<PlotCarSlotDescription>
	{
		public override string Type
		{
			get
			{
				return null;
			}
		}

		public GarageSwapCarsMessage(int entityId, PlotCarSlotDescription first, PlotCarSlotDescription second)
			: base((ReadOnlyEnum<PlotCarSlotDescription>)null, 0, (PlotCarSlotDescription)null, (PlotCarSlotDescription)null)
		{
		}

		public GarageSwapCarsMessage()
			: base((ReadOnlyEnum<PlotCarSlotDescription>)null, 0, (PlotCarSlotDescription)null, (PlotCarSlotDescription)null)
		{
		}
	}
}
