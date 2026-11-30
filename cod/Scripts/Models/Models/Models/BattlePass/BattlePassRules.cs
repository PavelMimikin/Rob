using Framework.Replication.EnumItem;
using Models.Models.BattleCharacter;
using Models.Models.Plot;
using Models.References;
using Models.References.BattlePass;

namespace Models.Models.BattlePass
{
	public static class BattlePassRules
	{
		public static bool TryGetActiveBattlePass(long now, out BattlePassDescription battlePassDescription)
		{
			battlePassDescription = null;
			return false;
		}

		public static bool IsBattlePassSkin(IEnumItem skin)
		{
			return false;
		}

		public static bool ContainsSkin(BattlePassDescription battlePassDescription, IEnumItem skin)
		{
			return false;
		}

		public static bool TryGetPreviousBattlePass(long now, out BattlePassDescription battlePassDescription)
		{
			battlePassDescription = null;
			return false;
		}

		public static bool CanBuyPremium(BattlePassDescription battlePassDescription, BattlePassModel battlePassModel)
		{
			return false;
		}

		public static bool CanBuyPremiumWithRewards(BattlePassDescription battlePassDescription, BattlePassModel battlePassModel, BattlePassAwardsModel battlePassAwardsModel)
		{
			return false;
		}

		public static int GetPremiumWithRewardsFullPrice(BattlePassDescription battlePassDescription)
		{
			return 0;
		}

		public static int GetPremiumWithRewardsPrice(BattlePassDescription battlePassDescription, BattlePassModel battlePassModel, BattlePassAwardsModel battlePassAwardsModel)
		{
			return 0;
		}

		public static int GetPrice(BattlePassDescription battlePassDescription, BattlePassRewardType type, int rewardIndex)
		{
			return 0;
		}

		public static BattlePassRewardRestriction GetRestriction(BattlePassDescription battlePassDescription, BattlePassRewardType type, int rewardIndex, BattlePassModel battlePassModel, BattlePassAwardsModel battlePassAwardsModel, int points, int spentPoints)
		{
			return BattlePassRewardRestriction.None;
		}

		public static bool CanClaimPremiumReward(BattlePassDescription battlePassDescription, int rewardIndex, BattlePassModel battlePassModel, BattlePassAwardsModel battlePassAwardsModel)
		{
			return false;
		}

		public static bool CanClaimFreeReward(BattlePassDescription battlePassDescription, int rewardIndex, BattlePassModel battlePassModel, BattlePassAwardsModel battlePassAwardsModel, BattleModeDescription battleMode, BattleCharacterModel battleCharacterModel, PlotModel selfPlotModel)
		{
			return false;
		}

		public static bool CanClaimMainReward(BattlePassDescription battlePassDescription, BattlePassModel battlePassModel, BattlePassAwardsModel battlePassAwardsModel)
		{
			return false;
		}

		public static bool CanClaimRepeatableReward(BattlePassDescription battlePassDescription, BattlePassModel battlePassModel, BattlePassAwardsModel battlePassAwardsModel, BattleModeDescription battleMode, BattleCharacterModel battleCharacterModel, PlotModel selfPlotModel)
		{
			return false;
		}

		public static bool IsPageUnlocked(BattlePassDescription battlePassDescription, BattlePassModel battlePassModel, BattlePassAwardsModel battlePassAwardsModel, int pageIndex)
		{
			return false;
		}

		public static bool IsPageUnlocked(BattlePassDescription battlePassDescription, int spentPoints, int pageIndex)
		{
			return false;
		}

		public static int GetSpentPoints(BattlePassDescription battlePassDescription, BattlePassModel battlePassModel, BattlePassAwardsModel battlePassAwardsModel)
		{
			return 0;
		}

		public static bool IsMainRewardUnlocked(BattlePassDescription battlePassDescription, BattlePassModel battlePassModel, BattlePassAwardsModel battlePassAwardsModel)
		{
			return false;
		}

		public static int GetPremiumRewardsCount(BattlePassDescription battlePassDescription)
		{
			return 0;
		}

		public static int GetClaimedPremiumRewardsCount(BattlePassDescription battlePassDescription, BattlePassModel battlePassModel, BattlePassAwardsModel battlePassAwardsModel)
		{
			return 0;
		}

		public static bool IsStartingRewardClaimed(BattlePassDescription battlePassDescription, int rewardIndex, BattlePassModel battlePassModel, BattlePassAwardsModel battlePassAwardsModel)
		{
			return false;
		}

		public static bool IsPremiumRewardClaimed(BattlePassDescription battlePassDescription, int rewardIndex, BattlePassModel battlePassModel, BattlePassAwardsModel battlePassAwardsModel)
		{
			return false;
		}

		public static bool IsMainRewardClaimed(BattlePassDescription battlePassDescription, BattlePassModel battlePassModel, BattlePassAwardsModel battlePassAwardsModel)
		{
			return false;
		}

		private static bool CanClaimItemReward(BattleModeDescription battleMode, BattleCharacterModel battleCharacterModel, PlotModel selfPlotModel)
		{
			return false;
		}

		private static bool IsUnlocked(BattlePassDescription battlePassDescription, BattlePassRewardType type, int rewardIndex, BattlePassModel battlePassModel, BattlePassAwardsModel battlePassAwardsModel)
		{
			return false;
		}

		private static BattlePassRewardRestriction GetLockRestriction(BattlePassDescription battlePassDescription, BattlePassRewardType type, int rewardIndex, BattlePassModel battlePassModel, int spentPoints)
		{
			return BattlePassRewardRestriction.None;
		}

		private static bool TryGetLockablePageIndex(BattlePassDescription battlePassDescription, BattlePassRewardType type, int rewardIndex, out int pageIndex)
		{
			pageIndex = default(int);
			return false;
		}
	}
}
