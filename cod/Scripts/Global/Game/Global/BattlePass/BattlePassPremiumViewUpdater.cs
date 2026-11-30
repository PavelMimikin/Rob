using Core.Updater;
using Framework.Core.Now;
using Models.Models.BattlePass;
using Models.References.BattlePass;

namespace Game.Global.BattlePass
{
	public class BattlePassPremiumViewUpdater : IUpdater
	{
		private readonly BattlePassModel _battlePassModel;

		private readonly BattlePassAwardsModel _battlePassAwards;

		private readonly BattlePassRewardInfo _rewardInfo;

		private readonly INow _now;

		private readonly BattlePassBannerView _view;

		private BattlePassDescription _battlePass;

		private int _obtainedVersion;

		public BattlePassPremiumViewUpdater(BattlePassModel battlePassModel, BattlePassAwardsModel battlePassAwards, BattlePassRewardInfo rewardInfo, INow now, BattlePassBannerView view)
		{
		}

		public void Update()
		{
		}
	}
}
