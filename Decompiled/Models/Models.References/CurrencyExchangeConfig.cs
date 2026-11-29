using References.Attributes;

namespace Models.References;

[BinarySerializable]
public class CurrencyExchangeConfig
{
	public long SellCryptoDelay { get; }

	public long SpreadSellCryptoDelay { get; }

	public long BuyCryptoDelay { get; }

	public long SpreadBuyCryptoDelay { get; }

	public ExpiringResourceDescription SellCryptoLimit { get; }

	public ExpiringResourceDescription BuyCryptoLimit { get; }

	public int CryptoCoinsPerTransactionLimit { get; }

	public float ExchangeRateGap { get; }

	public long RatePeriod { get; }

	public CurrencyExchangeConfig(long sellCryptoDelay, long spreadSellCryptoDelay, long buyCryptoDelay, long spreadBuyCryptoDelay, ExpiringResourceDescription sellCryptoLimit, ExpiringResourceDescription buyCryptoLimit, float exchangeRateGap, long ratePeriod, int cryptoCoinsPerTransactionLimit)
	{
	}
}
