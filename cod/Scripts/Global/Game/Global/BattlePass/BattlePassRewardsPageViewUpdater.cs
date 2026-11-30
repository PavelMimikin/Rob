using Core.Updater;
using Framework.Core.Now;
using Models.Models.BattlePass;
using Models.References.BattlePass;

namespace Game.Global.BattlePass
{
	public class BattlePassRewardsPageViewUpdater : IUpdater
	{
		private readonly BattlePassModel _battlePassModel;

		private readonly BattlePassAwardsModel _battlePassAwards;

		private readonly BattlePassRewardInfo _rewardInfo;

		private readonly int _pageIndex;

		private readonly INow _now;

		private readonly BattlePassRewardsPageView _view;

		private BattlePassDescription _battlePass;

		private int _obtainedVersion;

		public BattlePassRewardsPageViewUpdater(BattlePassModel battlePassModel, BattlePassAwardsModel battlePassAwards, BattlePassRewardInfo rewardInfo, int pageIndex, INow now, BattlePassRewardsPageView view)
		{
		}

		public void Update()
		{
		}

		private void SetSeason()
		{
		}

		private void SetProgress()
		{
		}
	}
}
