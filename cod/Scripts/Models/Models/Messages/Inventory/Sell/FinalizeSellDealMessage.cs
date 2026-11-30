using Framework.Ecs.Message;
using Framework.Replication.Data.Primitive;

namespace Models.Messages.Inventory.Sell
{
	public class FinalizeSellDealMessage : Message
	{
		private readonly IPrimitiveData<int> _entityId;

		public int BuyerEntityId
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

		public FinalizeSellDealMessage(int entityId)
		{
		}

		public FinalizeSellDealMessage()
		{
		}
	}
}
