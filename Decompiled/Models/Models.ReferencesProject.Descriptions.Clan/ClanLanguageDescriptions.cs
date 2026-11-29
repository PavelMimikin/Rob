using Framework.Replication.Enum;
using Models.References.Clan;

namespace Models.ReferencesProject.Descriptions.Clan;

public static class ClanLanguageDescriptions
{
	private static readonly Enum<ClanLanguageDescription> _enum;

	public static ReadOnlyEnum<ClanLanguageDescription> Enum => null;

	public static ClanLanguageDescription Ru { get; }

	public static ClanLanguageDescription Eng { get; }

	public static ClanLanguageDescription Fr { get; }

	public static ClanLanguageDescription De { get; }

	public static ClanLanguageDescription Pt { get; }

	public static ClanLanguageDescription Es { get; }

	private static ClanLanguageDescription New(string id)
	{
		return null;
	}
}
