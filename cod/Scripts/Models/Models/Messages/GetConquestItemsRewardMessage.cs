using Framework.Ecs.Message;
using Framework.Replication.Data.Primitive;

namespace Models.Messages
{
	public class GetConquestItemsRewardMessage : Message
	{
		private readonly IPrimitiveData<int> _entityId;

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

		public GetConquestItemsRewardMessage(int entityId)
		{
		}

		public GetConquestItemsRewardMessage()
		{
		}
	}
}
