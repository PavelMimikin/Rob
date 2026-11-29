using System;
using System.Collections.Generic;
using Models.References.ShopPack;
using Models.References.Steam;
using Models.Utils.EnumItem;
using References.Attributes;

namespace Models.References.Transaction;

[BinarySerializable]
public class TransactionDescription : MyEnumItem
{
	public Func<TransactionTierDescription> TierFunc { get; }

	public TransactionTierDescription Tier => null;

	public Func<CryptoCoinsPackDescription> CryptoCoinsPackFunc { get; }

	public CryptoCoinsPackDescription CryptoCoinsPack => null;

	public Func<ShopPackDescription> ShopPackFunc { get; }

	public ShopPackDescription ShopPack => null;

	public Lazy<IReadOnlyDictionary<SteamLanguageDescription, string>> SteamDescriptionsLazy { get; }

	public IReadOnlyDictionary<SteamLanguageDescription, string> SteamDescriptions => null;

	public TransactionDescription(string id, int index, Func<TransactionTierDescription> tierFunc, Func<CryptoCoinsPackDescription> cryptoCoinsPackFunc, Func<ShopPackDescription> shopPackFunc, Lazy<IReadOnlyDictionary<SteamLanguageDescription, string>> steamDescriptionsLazy)
		: base(null, 0)
	{
	}
}
