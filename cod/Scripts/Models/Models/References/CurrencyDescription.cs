namespace Models.References
{
	public static class CurrencyDescription
	{
		public const int MaxCoinsCount = int.MaxValue;

		public const int StartCryptoCoinsCount = 0;

		public const int MaxCryptoCoinsCount = int.MaxValue;

		public static int StartCoinsCount
		{
			get
			{
				return 0;
			}
		}
	}
}
