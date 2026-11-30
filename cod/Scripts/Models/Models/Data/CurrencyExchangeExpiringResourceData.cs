using System.Runtime.CompilerServices;
using Framework.Replication.Data;
using Framework.Replication.Data.Primitive;

namespace Models.Data
{
	public class CurrencyExchangeExpiringResourceData : CompositeData
	{
		[CompilerGenerated]
		private readonly IPrimitiveData<long> _003CSellCryptoTs_003Ek__BackingField;

		[CompilerGenerated]
		private readonly IPrimitiveData<int> _003CSellCryptoAmount_003Ek__BackingField;

		[CompilerGenerated]
		private readonly IPrimitiveData<long> _003CBuyCryptoTs_003Ek__BackingField;

		[CompilerGenerated]
		private readonly IPrimitiveData<int> _003CBuyCryptoAmount_003Ek__BackingField;

		public IPrimitiveData<long> SellCryptoTs
		{
			[CompilerGenerated]
			get
			{
				return _003CSellCryptoTs_003Ek__BackingField;
			}
		}

		public IPrimitiveData<int> SellCryptoAmount
		{
			[CompilerGenerated]
			get
			{
				return _003CSellCryptoAmount_003Ek__BackingField;
			}
		}

		public IPrimitiveData<long> BuyCryptoTs
		{
			[CompilerGenerated]
			get
			{
				return _003CBuyCryptoTs_003Ek__BackingField;
			}
		}

		public IPrimitiveData<int> BuyCryptoAmount
		{
			[CompilerGenerated]
			get
			{
				return _003CBuyCryptoAmount_003Ek__BackingField;
			}
		}
	}
}
