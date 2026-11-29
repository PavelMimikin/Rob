using System.Collections.Generic;
using Framework.Replication.Enum;
using Models.References.Steam;
using Models.References.Transaction;

namespace Models.ReferencesProject.Descriptions.Transaction;

public static class TransactionTierDescriptions
{
	private static readonly Enum<TransactionTierDescription> _enum;

	public static ReadOnlyEnum<TransactionTierDescription> Enum => null;

	public static TransactionTierDescription Tier499 { get; }

	public static TransactionTierDescription Tier999 { get; }

	public static TransactionTierDescription Tier1499 { get; }

	public static TransactionTierDescription Tier1999 { get; }

	public static TransactionTierDescription Tier2999 { get; }

	public static TransactionTierDescription Tier4999 { get; }

	private static TransactionTierDescription New(string id, int steamProductId, IReadOnlyDictionary<SteamCurrencyDescription, int> steamPriceAmounts, IReadOnlyDictionary<SteamLanguageDescription, string> steamDescriptions)
	{
		return null;
	}
}
