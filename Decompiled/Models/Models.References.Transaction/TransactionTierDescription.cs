using System;
using System.Collections.Generic;
using Models.References.Steam;
using Models.Utils.EnumItem;
using References.Attributes;

namespace Models.References.Transaction;

[BinarySerializable]
public class TransactionTierDescription : MyEnumItem
{
	public int SteamProductId { get; }

	public Lazy<IReadOnlyDictionary<SteamCurrencyDescription, int>> SteamPriceAmountsLazy { get; }

	public IReadOnlyDictionary<SteamCurrencyDescription, int> SteamPriceAmounts => null;

	public Lazy<IReadOnlyDictionary<SteamLanguageDescription, string>> SteamDescriptionsLazy { get; }

	public IReadOnlyDictionary<SteamLanguageDescription, string> SteamDescriptions => null;

	public TransactionTierDescription(string id, int index, int steamProductId, Lazy<IReadOnlyDictionary<SteamCurrencyDescription, int>> steamPriceAmountsLazy, Lazy<IReadOnlyDictionary<SteamLanguageDescription, string>> steamDescriptionsLazy)
		: base(null, 0)
	{
	}
}
