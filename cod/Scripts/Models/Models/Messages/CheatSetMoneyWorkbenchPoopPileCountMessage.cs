using Framework.Ecs.Message;
using Framework.Replication.Data.Primitive;

namespace Models.Messages
{
	public class CheatSetMoneyWorkbenchPoopPileCountMessage : Message
	{
		private readonly IPrimitiveData<int> _entityId;

		private readonly IPrimitiveData<int> _count;

		public int EntityId
		{
			get
			{
				return 0;
			}
		}

		public int Count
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

		public CheatSetMoneyWorkbenchPoopPileCountMessage(int entityId, int count)
		{
		}

		public CheatSetMoneyWorkbenchPoopPileCountMessage()
		{
		}
	}
}
