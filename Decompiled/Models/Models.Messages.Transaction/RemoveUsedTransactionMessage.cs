using Framework.Ecs.Message;
using Framework.Replication.Data.Primitive;

namespace Models.Messages.Transaction;

public class RemoveUsedTransactionMessage : Message
{
	private readonly IPrimitiveData<string> _orderId;

	public string OrderId => null;

	public override string Type => null;

	public RemoveUsedTransactionMessage(string orderId)
	{
	}

	public RemoveUsedTransactionMessage()
	{
	}
}
