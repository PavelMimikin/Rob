using System;
using System.Collections.Generic;
using Framework.Core.BinaryStream;
using Framework.Replication.Enum;
using Models.References.Steam;

namespace Models.References.Transaction
{
	public static class TransactionTierDescriptionBinarySerializer
	{
		public static void WriteTransactionTierDescription(this IBinaryWriteStream stream0, TransactionTierDescription value)
		{
		}

		public static bool TryReadTransactionTierDescription(this IBinaryReadStream stream0, ReadOnlyEnum<SteamCurrencyDescription> SteamCurrencyDescriptionEnum, ReadOnlyEnum<SteamLanguageDescription> SteamLanguageDescriptionEnum, out TransactionTierDescription value0)
		{
			value0 = null;
			return false;
		}

		private static bool TryReadLazy(this IBinaryReadStream stream0, ReadOnlyEnum<SteamCurrencyDescription> SteamCurrencyDescriptionEnum, out Lazy<IReadOnlyDictionary<SteamCurrencyDescription, int>> value0)
		{
			value0 = null;
			return false;
		}

		private static bool TryReadLazy(this IBinaryReadStream stream0, ReadOnlyEnum<SteamLanguageDescription> SteamLanguageDescriptionEnum, out Lazy<IReadOnlyDictionary<SteamLanguageDescription, string>> value0)
		{
			value0 = null;
			return false;
		}
	}
}
