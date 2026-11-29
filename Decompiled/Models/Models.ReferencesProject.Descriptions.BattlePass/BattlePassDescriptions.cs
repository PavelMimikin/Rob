using System.Collections.Generic;
using Framework.Replication.Enum;
using Models.References.BattlePass;

namespace Models.ReferencesProject.Descriptions.BattlePass;

public static class BattlePassDescriptions
{
	private static readonly Enum<BattlePassDescription> _enum;

	public static ReadOnlyEnum<BattlePassDescription> Enum => null;

	public static BattlePassDescription BattlePass1 { get; }

	private static BattlePassDescription New(string id, long startTs, long endTs, int premiumCryptoCoinsPrice, IReadOnlyList<BattlePassPageDescription> pages, IReadOnlyList<BattlePassPremiumRewardDescription> startingRewards, BattlePassPremiumRewardDescription mainReward, BattlePassRepeatableRewardDescription repeatableReward)
	{
		return null;
	}
}
