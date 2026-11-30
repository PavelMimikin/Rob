using Framework.Replication.Data;
using Framework.Replication.Data.Primitive;

namespace Models.Data.Settlement
{
	public class SettlementCashDatabaseData : CompositeData
	{
		public readonly IPrimitiveData<int> TaxCashAmount;

		public readonly IPrimitiveData<long> TaxCooldownStartTs;

		public readonly IPrimitiveData<int> TaxBonusAmount;

		public readonly IPrimitiveData<int> LaunderingTaxAmount;

		public readonly IPrimitiveData<int> PurchaseTaxAmount;

		public readonly IPrimitiveData<int> CashLockedAmount;

		public readonly IPrimitiveData<long> CashLockEndTs;

		public readonly IPrimitiveData<int> CashAmount;
	}
}
