using Framework.Replication.Enum;
using Models.References.Steam;

namespace Models.ReferencesProject.Descriptions.Steam;

public static class SteamLanguageDescriptions
{
	private static readonly Enum<SteamLanguageDescription> _enum;

	public static ReadOnlyEnum<SteamLanguageDescription> Enum => null;

	public static SteamLanguageDescription En { get; }

	public static SteamLanguageDescription Ru { get; }

	private static SteamLanguageDescription New(string id)
	{
		return null;
	}
}
