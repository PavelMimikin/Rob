using Framework.Replication.Enum;
using Models.References.Realm;

namespace Models.ReferencesProject.Descriptions.Realm;

public static class TierDescriptions
{
	private static readonly Enum<TierDescription> _enum;

	public static ReadOnlyEnum<TierDescription> Enum => null;

	public static TierDescription Tier1 { get; }

	public static TierDescription Tier2 { get; }

	public static TierDescription Tier3 { get; }

	private static TierDescription New(string id)
	{
		return null;
	}
}
