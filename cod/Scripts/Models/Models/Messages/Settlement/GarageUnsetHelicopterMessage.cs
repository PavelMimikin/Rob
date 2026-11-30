using Framework.Replication.Enum;
using Models.References;

namespace Models.Messages.Settlement
{
	public class GarageUnsetHelicopterMessage : GarageUnsetVehicleMessage<PlotHelicopterSlotDescription>
	{
		public override string Type
		{
			get
			{
				return null;
			}
		}

		public GarageUnsetHelicopterMessage(int entityId, PlotHelicopterSlotDescription slot)
			: base((ReadOnlyEnum<PlotHelicopterSlotDescription>)null, 0, (PlotHelicopterSlotDescription)null)
		{
		}

		public GarageUnsetHelicopterMessage()
			: base((ReadOnlyEnum<PlotHelicopterSlotDescription>)null, 0, (PlotHelicopterSlotDescription)null)
		{
		}
	}
}
