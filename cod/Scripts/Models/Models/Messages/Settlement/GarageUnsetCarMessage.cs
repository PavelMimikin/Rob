using Framework.Replication.Enum;
using Models.References;

namespace Models.Messages.Settlement
{
	public class GarageUnsetCarMessage : GarageUnsetVehicleMessage<PlotCarSlotDescription>
	{
		public override string Type
		{
			get
			{
				return null;
			}
		}

		public GarageUnsetCarMessage(int entityId, PlotCarSlotDescription slot)
			: base((ReadOnlyEnum<PlotCarSlotDescription>)null, 0, (PlotCarSlotDescription)null)
		{
		}

		public GarageUnsetCarMessage()
			: base((ReadOnlyEnum<PlotCarSlotDescription>)null, 0, (PlotCarSlotDescription)null)
		{
		}
	}
}
