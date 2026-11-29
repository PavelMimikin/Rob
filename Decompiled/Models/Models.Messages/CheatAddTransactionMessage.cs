using Framework.Ecs.Message;
using Framework.Replication.Data.Primitive;
using Models.References.Transaction;

namespace Models.Messages;

public class CheatAddTransactionMessage : Message
{
	private readonly IPrimitiveData<TransactionDescription> _transaction;

	public TransactionDescription Transaction => null;

	public override string Type => null;

	public CheatAddTransactionMessage(TransactionDescription transaction)
	{
	}

	public CheatAddTransactionMessage()
	{
	}
}
