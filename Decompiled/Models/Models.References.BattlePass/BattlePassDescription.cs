using System.Collections.Generic;
using Models.Utils.EnumItem;
using References.Attributes;

namespace Models.References.BattlePass;

[BinarySerializable]
public class BattlePassDescription : MyEnumItem
{
	public long StartTs { get; }

	public long EndTs { get; }

	public int PremiumCryptoCoinsPrice { get; }

	public IReadOnlyList<BattlePassPageDescription> Pages { get; }

	public IReadOnlyList<BattlePassPremiumRewardDescription> StartingRewards { get; }

	public BattlePassPremiumRewardDescription MainReward { get; }

	public BattlePassRepeatableRewardDescription RepeatableReward { get; }

	public IReadOnlyList<BattlePassFreeRewardDescription> FreeRewards { get; }

	public IReadOnlyList<int> FreeRewardPageIndexes { get; }

	public IReadOnlyList<BattlePassPremiumRewardDescription> PremiumRewards { get; }

	public IReadOnlyList<int> PremiumRewardPageIndexes { get; }

	public BattlePassDescription(string id, int index, long startTs, long endTs, int premiumCryptoCoinsPrice, IReadOnlyList<BattlePassPageDescription> pages, IReadOnlyList<BattlePassPremiumRewardDescription> startingRewards, BattlePassPremiumRewardDescription mainReward, BattlePassRepeatableRewardDescription repeatableReward)
		: base(null, 0)
	{
	}
}
