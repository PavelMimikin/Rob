using Models.Models.CarUpgradesHolderModel;

namespace Models.Messages.Vehicle.Car
{
	public class OpenPlotCarUpgradesHolderMessage : CarUpgradesHolderMessage
	{
		public override string Type
		{
			get
			{
				return null;
			}
		}

		public OpenPlotCarUpgradesHolderMessage(int entityId, CarUpgradesHolderTypeDescription holderType)
			: base(0, null)
		{
		}

		public OpenPlotCarUpgradesHolderMessage()
			: base(0, null)
		{
		}
	}
}
