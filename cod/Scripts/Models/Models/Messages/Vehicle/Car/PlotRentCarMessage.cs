using Framework.Ecs.Message;
using Models.Data;

namespace Models.Messages.Vehicle.Car
{
	public class PlotRentCarMessage : Message
	{
		private readonly BattleEntityIdData _garageEntityId;

		public int GarageEntityId
		{
			get
			{
				return 0;
			}
		}

		public override string Type
		{
			get
			{
				return null;
			}
		}

		public PlotRentCarMessage(int garageEntityId)
		{
		}

		public PlotRentCarMessage()
		{
		}
	}
}
