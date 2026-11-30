using System.Collections.Generic;
using Models.Data.Transaction;
using Models.References.Transaction;

namespace Models.Models.UsedTransactions
{
	public class UsedTransactionsModel
	{
		private readonly UsedTransactionsData _data;

		public TransactionDescription this[string id]
		{
			get
			{
				return null;
			}
		}

		public UsedTransactionsModel(UsedTransactionsData data)
		{
		}

		public bool Contains(string id)
		{
			return false;
		}

		public void Add(string id, TransactionDescription transaction)
		{
		}

		public void Remove(string id)
		{
		}

		public void Clear()
		{
		}

		public Dictionary<string, Framework.Replication.Data.Primitive.IPrimitiveData<TransactionDescription>>.KeyCollection.Enumerator GetEnumerator()
		{
			return default(Dictionary<string, Framework.Replication.Data.Primitive.IPrimitiveData<TransactionDescription>>.KeyCollection.Enumerator);
		}
	}
}
