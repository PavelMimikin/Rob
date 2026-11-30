using System;
using Content;
using Core;
using Core.Pool;
using Core.Updater;
using Framework.Core.Now;
using Game.Common;
using Game.Global.TooltipMini;
using Game.Global.UI.SkinCenter;
using Models.Models.BattlePass;
using Models.References.BattlePass;

namespace Game.Global.BattlePass
{
	public class BattlePassRewardsUpdater : IUpdater
	{
		private readonly SkinCenterDialogModel _dialogModel;

		private readonly BattlePassModel _battlePassModel;

		private readonly BattlePassAwardsModel _battlePassAwards;

		private readonly INow _now;

		private readonly BattlePassRewardsView _view;

		private readonly IUpdater[] _updaters;

		private readonly IUpdater[] _visibleUpdaters;

		private bool? _isVisible;

		private BattlePassDescription _openedBattlePass;

		public BattlePassRewardsUpdater(SkinCenterDialogModel dialogModel, SkinCenterBattlePassModel skinCenterBattlePassModel, SkinCenterBattlePassViewModel skinCenterBattlePassViewModel, BattlePassModel battlePassModel, BattlePassAwardsModel battlePassAwards, Func<int> getPoints, Func<bool> canBuyItemRewards, INow now, TooltipMiniModel tooltipMiniModel, UpdaterPool updaterPool, GlobalScreenContent globalScreenContent, BattlePassRewardsView view, IComponentInstantiateContent<BattlePassRewardView> rewardContent, IComponentInstantiateContent<BattlePassRewardsPageView> pageContent, IComponentInstantiateContent<BattlePassPageIndicatorView> pageIndicatorContent, IRegisterDisposable registerDisposable)
		{
		}

		public void Update()
		{
		}

		private void UpdateRewards()
		{
		}

		private void Open()
		{
		}
	}
}
