using Models.Models.CarUpgradesHolderModel;

namespace Models.Messages.Vehicle.Car
{
	public class OpenCarUpgradesHolderMessage : CarUpgradesHolderMessage
	{
		public override string Type
		{
			get
			{
				return null;
			}
		}

		public OpenCarUpgradesHolderMessage(int entityId, CarUpgradesHolderTypeDescription holderType)
			: base(0, null)
		{
		}

		public OpenCarUpgradesHolderMessage()
			: base(0, null)
		{
		}
	}
}
