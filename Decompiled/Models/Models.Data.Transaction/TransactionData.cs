using Framework.Replication.Data;
using Framework.Replication.Data.Primitive;
using Models.References.Transaction;

namespace Models.Data.Transaction;

public class TransactionData : CompositeData
{
	public IPrimitiveData<TransactionTierDescription> Tier { get; }

	public IPrimitiveData<long> Ts { get; }
}
