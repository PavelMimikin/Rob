using Framework.Replication.Enum;
using Models.References;

namespace Models.Messages.Settlement
{
	public class GarageSwapHelicoptersMessage : GarageSwapVehiclesMessage<PlotHelicopterSlotDescription>
	{
		public override string Type
		{
			get
			{
				return null;
			}
		}

		public GarageSwapHelicoptersMessage(int entityId, PlotHelicopterSlotDescription first, PlotHelicopterSlotDescription second)
			: base((ReadOnlyEnum<PlotHelicopterSlotDescription>)null, 0, (PlotHelicopterSlotDescription)null, (PlotHelicopterSlotDescription)null)
		{
		}

		public GarageSwapHelicoptersMessage()
			: base((ReadOnlyEnum<PlotHelicopterSlotDescription>)null, 0, (PlotHelicopterSlotDescription)null, (PlotHelicopterSlotDescription)null)
		{
		}
	}
}
