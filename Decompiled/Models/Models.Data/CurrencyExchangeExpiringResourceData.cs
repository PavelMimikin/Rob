using Framework.Replication.Data;
using Framework.Replication.Data.Primitive;

namespace Models.Data;

public class CurrencyExchangeExpiringResourceData : CompositeData
{
	public IPrimitiveData<long> SellCryptoTs { get; }

	public IPrimitiveData<int> SellCryptoAmount { get; }

	public IPrimitiveData<long> BuyCryptoTs { get; }

	public IPrimitiveData<int> BuyCryptoAmount { get; }
}
