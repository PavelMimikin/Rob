using System;
using System.Collections.Generic;
using Framework.Core.BinaryStream;
using Framework.Replication.Enum;
using Models.References.ShopPack;
using Models.References.Steam;

namespace Models.References.Transaction
{
	public static class TransactionDescriptionBinarySerializer
	{
		public static void WriteTransactionDescription(this IBinaryWriteStream stream0, TransactionDescription value)
		{
		}

		public static bool TryReadTransactionDescription(this IBinaryReadStream stream0, ReadOnlyEnum<CryptoCoinsPackDescription> CryptoCoinsPackDescriptionEnum, ReadOnlyEnum<ShopPackDescription> ShopPackDescriptionEnum, ReadOnlyEnum<SteamLanguageDescription> SteamLanguageDescriptionEnum, ReadOnlyEnum<TransactionTierDescription> TransactionTierDescriptionEnum, out TransactionDescription value0)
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
