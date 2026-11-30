using System;
using Framework.Replication.Data.Dictionary;
using Framework.Replication.Data.Primitive;
using Framework.Replication.PrimitiveSerializer;
using Models.References.Transaction;

namespace Models.Data.Transaction
{
	public class UsedTransactionsData : DictionaryData<string, IPrimitiveData<TransactionDescription>>
	{
		public UsedTransactionsData()
			: base(0, (IPrimitiveSerializer<string>)null, (Func<string, IPrimitiveData<TransactionDescription>>)null)
		{
		}
	}
}
