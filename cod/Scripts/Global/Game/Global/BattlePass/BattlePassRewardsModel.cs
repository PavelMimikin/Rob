namespace Game.Global.BattlePass
{
	public class BattlePassRewardsModel
	{
		public int PageIndex { get; private set; }

		public int PageCount { get; set; }

		public bool IsScrollJumpRequested { get; set; }

		public bool IsScrollToSelectedRequested { get; set; }

		public BattlePassRewardId SelectedReward { get; private set; }

		public BattlePassRewardId? RequestedReward { get; private set; }

		public bool IsSexSwitchRequested { get; set; }

		public void Request(BattlePassRewardId reward)
		{
		}

		public void Open(int pageIndex, BattlePassRewardId reward)
		{
		}

		public void ScrollPages(int direction)
		{
		}

		public void ScrollToPage(int pageIndex)
		{
		}

		public void SelectReward(BattlePassRewardId reward)
		{
		}
	}
}
