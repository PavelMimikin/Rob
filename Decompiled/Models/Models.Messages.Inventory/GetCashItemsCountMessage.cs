using Framework.Ecs.Message;
using Framework.Replication.Data.Primitive;

namespace Models.Messages.Inventory;

public class GetCashItemsCountMessage : Message
{
	private readonly IPrimitiveData<int> _traderEntityId;

	public int TraderEntityId => 0;

	public override string Type => null;

	public GetCashItemsCountMessage(int traderEntityId)
	{
	}

	public GetCashItemsCountMessage()
	{
	}
}
