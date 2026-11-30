using Framework.Ecs.Message;
using Models.Data;

namespace Models.Messages.Vehicle.Car
{
	public class RentCarMessage : Message
	{
		private readonly BattleEntityIdData _vehicleSpawnerEntityId;

		public int VehicleSpawnerEntityId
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

		public RentCarMessage(int vehicleSpawnerEntityId)
		{
		}

		public RentCarMessage()
		{
		}
	}
}
