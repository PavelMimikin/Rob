using System.Collections.Generic;
using Framework.Replication.Enum;
using Models.References;
using Models.References.ShopPack;
using Models.References.Steam;
using Models.References.Transaction;

namespace Models.ReferencesProject.Descriptions.Transaction;

public static class TransactionDescriptions
{
	private static readonly Enum<TransactionDescription> _enum;

	public static ReadOnlyEnum<TransactionDescription> Enum => null;

	public static TransactionDescription CryptoCoinsPack0 { get; }

	public static TransactionDescription CryptoCoinsPack1 { get; }

	public static TransactionDescription CryptoCoinsPack2 { get; }

	public static TransactionDescription CryptoCoinsPack3 { get; }

	public static TransactionDescription CryptoCoinsPack4 { get; }

	public static TransactionDescription CryptoCoinsPack5 { get; }

	private static TransactionDescription New(string id, TransactionTierDescription tier, IReadOnlyDictionary<SteamLanguageDescription, string> steamDescriptions, CryptoCoinsPackDescription cryptoCoinsPack = null, ShopPackDescription shopPack = null)
	{
		return null;
	}
}
