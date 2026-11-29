using Framework.Replication.Enum;
using Models.References.Steam;

namespace Models.ReferencesProject.Descriptions.Steam;

public static class SteamCurrencyDescriptions
{
	private static readonly Enum<SteamCurrencyDescription> _enum;

	public static ReadOnlyEnum<SteamCurrencyDescription> Enum => null;

	public static SteamCurrencyDescription Usd { get; }

	public static SteamCurrencyDescription Rub { get; }

	private static SteamCurrencyDescription New(string id, int amountStep = 1)
	{
		return null;
	}
}
