using Framework.Replication.Data;
using Framework.Replication.Data.Primitive;

namespace Models.Data.Settlement
{
	public class SettlementCashPublicData : CompositeData
	{
		public readonly IPrimitiveData<bool> IsRequesting;

		public readonly IPrimitiveData<int> TaxCashAmount;

		public readonly IPrimitiveData<int> TaxBonusAmount;

		public readonly IPrimitiveData<long> TaxCooldownStartTs;

		public readonly IPrimitiveData<int> CashLockedAmount;

		public readonly IPrimitiveData<long> CashLockEndTs;

		public readonly IPrimitiveData<int> CashAmount;

		public SettlementCashPublicData()
		{
		}

		public SettlementCashPublicData(SettlementCashDatabaseData databaseData)
		{
		}
	}
}
