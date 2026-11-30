using Framework.Ecs.Message;
using Framework.Replication.Data.Primitive;
using Models.References.Transaction;

namespace Models.Messages
{
	public class CheatAddTransactionMessage : Message
	{
		private readonly IPrimitiveData<TransactionDescription> _transaction;

		public TransactionDescription Transaction
		{
			get
			{
				return null;
			}
		}

		public override string Type
		{
			get
			{
				return null;
			}
		}

		public CheatAddTransactionMessage(TransactionDescription transaction)
		{
		}

		public CheatAddTransactionMessage()
		{
		}
	}
}
