using Framework.Replication.Enum;
using Models.References;

namespace Models.ReferencesProject.Descriptions;

public static class CryptoCoinsPackDescriptions
{
	private static readonly Enum<CryptoCoinsPackDescription> _enum;

	public static ReadOnlyEnum<CryptoCoinsPackDescription> Enum => null;

	public static CryptoCoinsPackDescription Pack0 { get; }

	public static CryptoCoinsPackDescription Pack1 { get; }

	public static CryptoCoinsPackDescription Pack2 { get; }

	public static CryptoCoinsPackDescription Pack3 { get; }

	public static CryptoCoinsPackDescription Pack4 { get; }

	public static CryptoCoinsPackDescription Pack5 { get; }

	private static CryptoCoinsPackDescription New(string id, int baseCryptoCoinsCount, int bonusCryptoCoinsCount, float discount)
	{
		return null;
	}
}
