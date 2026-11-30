using System.Collections.Generic;
using Models.References.Steam;
using Models.References.Transaction;

namespace Game.Global.Payments
{
	public static class PaymentsRules
	{
		private static readonly Dictionary<SteamCurrencyDescription, SteamLanguageDescription> _currencyLanguages;

		public static bool TryGetTransaction(TransactionTierDescription tier, out TransactionDescription transaction)
		{
			transaction = null;
			return false;
		}

		public static bool TryGetPrice(TransactionTierDescription tier, SteamCurrencyDescription userCurrency, out SteamCurrencyDescription currency, out int amount)
		{
			currency = null;
			amount = default(int);
			return false;
		}

		public static SteamLanguageDescription GetSteamLanguage(TransactionTierDescription tier, SteamCurrencyDescription currency)
		{
			return null;
		}

		private static SteamCurrencyDescription GetPriceCurrency(TransactionTierDescription tier, SteamCurrencyDescription userCurrency)
		{
			return null;
		}
	}
}
