using Models.Models.CarUpgradesHolderModel;

namespace Models.Messages.Vehicle.Car
{
	public class ClosePlotCarUpgradesHolderMessage : CarUpgradesHolderMessage
	{
		public override string Type
		{
			get
			{
				return null;
			}
		}

		public ClosePlotCarUpgradesHolderMessage(int entityId, CarUpgradesHolderTypeDescription holderType)
			: base(0, null)
		{
		}

		public ClosePlotCarUpgradesHolderMessage()
			: base(0, null)
		{
		}
	}
}
