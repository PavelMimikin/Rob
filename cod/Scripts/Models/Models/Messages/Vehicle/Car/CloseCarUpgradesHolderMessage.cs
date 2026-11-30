using Models.Models.CarUpgradesHolderModel;

namespace Models.Messages.Vehicle.Car
{
	public class CloseCarUpgradesHolderMessage : CarUpgradesHolderMessage
	{
		public override string Type
		{
			get
			{
				return null;
			}
		}

		public CloseCarUpgradesHolderMessage(int entityId, CarUpgradesHolderTypeDescription holderType)
			: base(0, null)
		{
		}

		public CloseCarUpgradesHolderMessage()
			: base(0, null)
		{
		}
	}
}
