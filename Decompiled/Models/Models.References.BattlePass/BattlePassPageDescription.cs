using System.Collections.Generic;
using References.Attributes;

namespace Models.References.BattlePass;

[BinarySerializable]
public class BattlePassPageDescription
{
	public int UnlockThreshold { get; }

	public IReadOnlyList<BattlePassFreeRewardDescription> FreeRewards { get; }

	public IReadOnlyList<BattlePassPremiumRewardDescription> PremiumRewards { get; }

	public BattlePassPageDescription(int unlockThreshold, IReadOnlyList<BattlePassFreeRewardDescription> freeRewards, IReadOnlyList<BattlePassPremiumRewardDescription> premiumRewards)
	{
	}

	public static BattlePassPageDescription New(int unlockThreshold, IReadOnlyList<BattlePassFreeRewardDescription> freeRewards, IReadOnlyList<BattlePassPremiumRewardDescription> premiumRewards)
	{
		return null;
	}
}
