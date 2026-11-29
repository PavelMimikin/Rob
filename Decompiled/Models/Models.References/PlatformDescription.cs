using Framework.Replication.Enum;
using Framework.Replication.EnumItem;

namespace Models.References;

public class PlatformDescription : EnumItem
{
	private static readonly Enum<PlatformDescription> _enum;

	public static ReadOnlyEnum<PlatformDescription> Enum => null;

	public static PlatformDescription Pc { get; }

	public static PlatformDescription Mobile { get; }

	private PlatformDescription(string id)
		: base(null, 0)
	{
	}

	public static PlatformDescription MergePartyMembersPlatforms(PlatformDescription first, PlatformDescription second)
	{
		return null;
	}

	private static bool IsCombination(PlatformDescription item1, PlatformDescription item2, PlatformDescription value1, PlatformDescription value2)
	{
		return false;
	}
}
