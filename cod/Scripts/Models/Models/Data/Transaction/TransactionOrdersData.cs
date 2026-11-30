using System;
using Framework.Replication.Data.Dictionary;
using Framework.Replication.PrimitiveSerializer;

namespace Models.Data.Transaction
{
	public class TransactionOrdersData : DictionaryData<string, TransactionData>
	{
		public TransactionOrdersData()
			: base(0, (IPrimitiveSerializer<string>)null, (Func<string, TransactionData>)null)
		{
		}
	}
}
