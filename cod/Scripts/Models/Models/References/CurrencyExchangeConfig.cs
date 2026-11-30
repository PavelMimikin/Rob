using System.Runtime.CompilerServices;
using References.Attributes;

namespace Models.References
{
	[BinarySerializable]
	public class CurrencyExchangeConfig
	{
		[CompilerGenerated]
		private readonly long _003CSellCryptoDelay_003Ek__BackingField;

		[CompilerGenerated]
		private readonly long _003CSpreadSellCryptoDelay_003Ek__BackingField;

		[CompilerGenerated]
		private readonly long _003CBuyCryptoDelay_003Ek__BackingField;

		[CompilerGenerated]
		private readonly long _003CSpreadBuyCryptoDelay_003Ek__BackingField;

		[CompilerGenerated]
		private readonly ExpiringResourceDescription _003CSellCryptoLimit_003Ek__BackingField;

		[CompilerGenerated]
		private readonly ExpiringResourceDescription _003CBuyCryptoLimit_003Ek__BackingField;

		[CompilerGenerated]
		private readonly int _003CCryptoCoinsPerTransactionLimit_003Ek__BackingField;

		[CompilerGenerated]
		private readonly float _003CExchangeRateGap_003Ek__BackingField;

		[CompilerGenerated]
		private readonly long _003CRatePeriod_003Ek__BackingField;

		public long SellCryptoDelay
		{
			[CompilerGenerated]
			get
			{
				return _003CSellCryptoDelay_003Ek__BackingField;
			}
		}

		public long SpreadSellCryptoDelay
		{
			[CompilerGenerated]
			get
			{
				return _003CSpreadSellCryptoDelay_003Ek__BackingField;
			}
		}

		public long BuyCryptoDelay
		{
			[CompilerGenerated]
			get
			{
				return _003CBuyCryptoDelay_003Ek__BackingField;
			}
		}

		public long SpreadBuyCryptoDelay
		{
			[CompilerGenerated]
			get
			{
				return _003CSpreadBuyCryptoDelay_003Ek__BackingField;
			}
		}

		public ExpiringResourceDescription SellCryptoLimit
		{
			[CompilerGenerated]
			get
			{
				return _003CSellCryptoLimit_003Ek__BackingField;
			}
		}

		public ExpiringResourceDescription BuyCryptoLimit
		{
			[CompilerGenerated]
			get
			{
				return _003CBuyCryptoLimit_003Ek__BackingField;
			}
		}

		public int CryptoCoinsPerTransactionLimit
		{
			[CompilerGenerated]
			get
			{
				return _003CCryptoCoinsPerTransactionLimit_003Ek__BackingField;
			}
		}

		public float ExchangeRateGap
		{
			[CompilerGenerated]
			get
			{
				return _003CExchangeRateGap_003Ek__BackingField;
			}
		}

		public long RatePeriod
		{
			[CompilerGenerated]
			get
			{
				return _003CRatePeriod_003Ek__BackingField;
			}
		}

		public CurrencyExchangeConfig(long sellCryptoDelay, long spreadSellCryptoDelay, long buyCryptoDelay, long spreadBuyCryptoDelay, ExpiringResourceDescription sellCryptoLimit, ExpiringResourceDescription buyCryptoLimit, float exchangeRateGap, long ratePeriod, int cryptoCoinsPerTransactionLimit)
		{
		}
	}
}
