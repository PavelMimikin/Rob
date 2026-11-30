using System;
using Framework.Replication.Data.Dictionary;
using Framework.Replication.PrimitiveSerializer;
using Models.References.Transaction;

namespace Models.Data.Transaction
{
	public class TransactionsData : DictionaryData<TransactionDescription, TransactionOrdersData>
	{
		public TransactionsData()
			: base(0, (IPrimitiveSerializer<TransactionDescription>)null, (Func<TransactionDescription, TransactionOrdersData>)null)
		{
		}
	}
}
