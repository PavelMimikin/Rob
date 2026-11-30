using System;
using System.Collections.Generic;
using Models.Models.BattlePass;
using Models.References.BattlePass;

namespace Game.Global.BattlePass
{
	public static class BattlePassRewardsPageRules
	{
		private static readonly List<BattlePassRewardId> _goToRewards;

		public static BattlePassRewardRestriction GetRestriction(BattlePassDescription battlePass, BattlePassRewardId reward, BattlePassModel model, BattlePassAwardsModel awards, int points, int spentPoints, bool canBuyItemRewards)
		{
			return BattlePassRewardRestriction.None;
		}

		public static bool IsNotAvailableHere(BattlePassRewardId reward, bool canBuyItemRewards)
		{
			return false;
		}

		public static bool IsLocking(BattlePassRewardRestriction restriction)
		{
			return false;
		}

		public static bool IsItemReward(BattlePassRewardId reward)
		{
			return false;
		}

		public static bool IsLastPage(BattlePassDescription battlePass, int pageIndex)
		{
			return false;
		}

		public static bool HasFreeRewards(BattlePassDescription battlePass, int pageIndex)
		{
			return false;
		}

		public static bool HasPremiumRewards(BattlePassDescription battlePass, int pageIndex)
		{
			return false;
		}

		public static void FillRewards(BattlePassDescription battlePass, int pageIndex, BattlePassRewardType type, List<BattlePassRewardId> rewards)
		{
		}

		public static BattlePassPremiumRewardDescription GetPremiumReward(BattlePassDescription battlePass, BattlePassRewardId reward)
		{
			return null;
		}

		public static int GetPageIndex(BattlePassDescription battlePass, BattlePassRewardId reward)
		{
			return 0;
		}

		public static int GetLastUnlockedPage(BattlePassDescription battlePass, BattlePassModel model, BattlePassAwardsModel awards)
		{
			return 0;
		}

		public static bool IsObtained(BattlePassDescription battlePass, BattlePassRewardId reward, BattlePassModel model, BattlePassAwardsModel awards)
		{
			return false;
		}

		public static ValueTuple<int, int> GetProgress(BattlePassDescription battlePass, int pageIndex, BattlePassModel model, BattlePassAwardsModel awards)
		{
			return default(ValueTuple<int, int>);
		}

		public static BattlePassRewardId GetGoToReward(BattlePassDescription battlePass, BattlePassModel model, BattlePassAwardsModel awards)
		{
			return default(BattlePassRewardId);
		}

		private static bool TryGetFirstNotObtained(BattlePassDescription battlePass, int pageIndex, BattlePassRewardType type, BattlePassModel model, BattlePassAwardsModel awards, out BattlePassRewardId reward)
		{
			reward = default(BattlePassRewardId);
			return false;
		}

		private static void FillStarting(BattlePassDescription battlePass, List<BattlePassRewardId> rewards)
		{
		}

		private static void FillByPage(IReadOnlyList<int> pageIndexes, int pageIndex, BattlePassRewardType type, List<BattlePassRewardId> rewards)
		{
		}
	}
}
