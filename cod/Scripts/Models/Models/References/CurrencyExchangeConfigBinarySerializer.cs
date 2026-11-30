using Framework.Core.BinaryStream;

namespace Models.References
{
	public static class CurrencyExchangeConfigBinarySerializer
	{
		public static void WriteCurrencyExchangeConfig(this IBinaryWriteStream stream0, CurrencyExchangeConfig value)
		{
		}

		public static bool TryReadCurrencyExchangeConfig(this IBinaryReadStream stream0, out CurrencyExchangeConfig value0)
		{
			value0 = null;
			return false;
		}
	}
}
