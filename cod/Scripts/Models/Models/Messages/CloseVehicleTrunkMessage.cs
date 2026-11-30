using Framework.Ecs.Message;
using Models.Data;

namespace Models.Messages
{
	public class CloseVehicleTrunkMessage : Message
	{
		private readonly BattleEntityIdData _entityId;

		public int EntityId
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

		public CloseVehicleTrunkMessage(int entityId)
		{
		}

		public CloseVehicleTrunkMessage()
		{
		}
	}
}
