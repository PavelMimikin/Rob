using System;
using Core.Updater;
using Framework.Core.Now;
using Models.Models.BattlePass;
using Models.References.BattlePass;
using Models.References.Character.Customizer;

namespace Game.Global.BattlePass
{
	public class BattlePassRewardsSelectedViewUpdater : IUpdater
	{
		private readonly BattlePassModel _battlePassModel;

		private readonly BattlePassAwardsModel _battlePassAwards;

		private readonly BattlePassRewardsModel _rewardsModel;

		private readonly Func<bool> _canBuyItemRewards;

		private readonly BattlePassRewardInfo _rewardInfo;

		private readonly INow _now;

		private readonly BattlePassRewardsView _view;

		private BattlePassDescription _battlePass;

		private BattlePassRewardId _reward;

		private CharacterSexDescription _sex;

		private int _obtainedVersion;

		private int _points;

		private bool _isItemRewardsBuyable;

		public BattlePassRewardsSelectedViewUpdater(BattlePassModel battlePassModel, BattlePassAwardsModel battlePassAwards, BattlePassRewardsModel rewardsModel, Func<bool> canBuyItemRewards, BattlePassRewardInfo rewardInfo, INow now, BattlePassRewardsView view)
		{
		}

		public void Update()
		{
		}

		private void SetInfo()
		{
		}

		private void SetState()
		{
		}

		private static BattlePassRewardsView.PriceState GetPriceState(BattlePassRewardRestriction restriction)
		{
			return BattlePassRewardsView.PriceState.Normal;
		}
	}
}
