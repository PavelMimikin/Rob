using System;
using Framework.Replication.Enum;
using Models.References.RobberAuthority;

namespace Models.ReferencesProject.Descriptions.RobberAuthority;

public static class RobberAuthorityLevelDescriptions
{
	private static readonly Enum<RobberAuthorityLevelDescription> _enum;

	public static ReadOnlyEnum<RobberAuthorityLevelDescription> Enum => null;

	public static RobberAuthorityLevelDescription Level1 { get; }

	public static RobberAuthorityLevelDescription Level2 { get; }

	public static RobberAuthorityLevelDescription Level3 { get; }

	public static RobberAuthorityLevelDescription Level4 { get; }

	public static RobberAuthorityLevelDescription Level5 { get; }

	private static RobberAuthorityLevelDescription New(string id, Func<RobberAuthorityLevelDescription> nextLevel, int pointsRequired, float exchangeCargoRevenueAdditiveModifier, float sellLootRevenueAdditiveModifier)
	{
		return null;
	}
}
