using Framework.Ecs.Message;
using Models.Data;

namespace Models.Messages.Inventory
{
	public class SubscribeEntityMessage : Message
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

		public SubscribeEntityMessage(int entityId)
		{
		}

		public SubscribeEntityMessage()
		{
		}
	}
}
