using System;
using Content;
using Core;
using Core.Pool;
using Core.Updater;
using Framework.Core.Now;
using Game.Common;
using Game.Global.SkinCenter;
using Game.Global.TooltipMini;
using Game.Global.UI.SkinCenter;
using Models.Models.BattlePass;

namespace Game.Global.BattlePass
{
	public class BattlePassBannerUpdater : IUpdater
	{
		private readonly SkinCenterDialogModel _dialogModel;

		private readonly BattlePassBannerView _view;

		private readonly IUpdater[] _updaters;

		private bool? _isVisible;

		public BattlePassBannerUpdater(SkinCenterDialogModel dialogModel, SkinCenterBattlePassModel skinCenterBattlePassModel, SkinCenterBattlePassViewModel skinCenterBattlePassViewModel, BattlePassModel battlePassModel, BattlePassAwardsModel battlePassAwards, BattlePassContentLoadingModel battlePassContentLoadingModel, Func<int> getPoints, SkinCenterModel skinCenterModel, INow now, TooltipMiniModel tooltipMiniModel, UpdaterPool updaterPool, GlobalScreenContent globalScreenContent, BattlePassBannerView view, IComponentInstantiateContent<BattlePassRewardView> rewardContent, IComponentInstantiateContent<BattlePassMoreRewardsView> moreRewardsContent, IRegisterDisposable registerDisposable)
		{
		}

		public void Update()
		{
		}
	}
}
