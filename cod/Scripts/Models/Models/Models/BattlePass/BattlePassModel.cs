using Models.Data.BattlePass;
using Models.References.BattlePass;

namespace Models.Models.BattlePass
{
	public class BattlePassModel
	{
		private readonly BattlePassesData _data;

		public BattlePassModel(BattlePassesData data)
		{
		}

		public bool IsPremiumBought(BattlePassDescription description)
		{
			return false;
		}

		public void SetPremiumBought(BattlePassDescription description)
		{
		}

		public bool IsMainRewardClaimed(BattlePassDescription description)
		{
			return false;
		}

		public void ClaimMainReward(BattlePassDescription description)
		{
		}

		public bool IsPremiumRewardClaimed(BattlePassDescription description, int rewardIndex)
		{
			return false;
		}

		public void ClaimPremiumReward(BattlePassDescription description, int rewardIndex)
		{
		}

		public bool IsFreeRewardClaimed(BattlePassDescription description, int rewardIndex)
		{
			return false;
		}

		public void ClaimFreeReward(BattlePassDescription description, int rewardIndex)
		{
		}

		public int GetClaimedRewardsCount(BattlePassDescription description)
		{
			return 0;
		}

		public int GetClaimedRepeatableRewardsCount(BattlePassDescription description)
		{
			return 0;
		}

		public void ClaimRepeatableReward(BattlePassDescription description)
		{
		}

		public void Clear()
		{
		}

		private BattlePassData GetData(BattlePassDescription description)
		{
			return null;
		}
	}
}
