using Framework.Ecs.Message;
using Framework.Replication.Data.Primitive;

namespace Models.Messages
{
	public class CheatClearMoneyWorkbenchPoopPileMessage : Message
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

		public CheatClearMoneyWorkbenchPoopPileMessage(int entityId)
		{
		}

		public CheatClearMoneyWorkbenchPoopPileMessage()
		{
		}
	}
}
