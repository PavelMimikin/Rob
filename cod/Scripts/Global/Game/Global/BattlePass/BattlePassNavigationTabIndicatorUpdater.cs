using Core.Updater;
using Framework.Core.Now;
using Game.Global.SkinCenter.UI.Views;
using Game.Global.UI;
using Models.Models.BattlePass;
using Models.References.BattlePass;

namespace Game.Global.BattlePass
{
	public class BattlePassNavigationTabIndicatorUpdater : IUpdater
	{
		private readonly BattlePassModel _battlePassModel;

		private readonly BattlePassAwardsModel _battlePassAwards;

		private readonly INow _now;

		private readonly NewContentIndicatorView _indicator;

		private BattlePassDescription _battlePass;

		private int _claimedRewardsCount;

		private bool _isPremiumBought;

		private bool _isMainRewardClaimed;

		private bool? _isClaimable;

		public BattlePassNavigationTabIndicatorUpdater(BattlePassModel battlePassModel, BattlePassAwardsModel battlePassAwards, INow now, SkinCenterDialogView view)
		{
		}

		public void Update()
		{
		}

		private void SetClaimable(bool isClaimable)
		{
		}
	}
}
