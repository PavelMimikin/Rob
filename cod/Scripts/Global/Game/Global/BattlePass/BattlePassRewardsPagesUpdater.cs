using System.Collections.Generic;
using Content;
using Content.Disposable;
using Core;
using Core.Pool;
using Core.Updater;
using Framework.Core.Now;
using Game.Global.TooltipMini;
using Game.Global.UI.SkinCenter;
using Models.Models.BattlePass;
using Models.References.BattlePass;

namespace Game.Global.BattlePass
{
	public class BattlePassRewardsPagesUpdater : IUpdater
	{
		private const float _scrollSmoothTime = 0.12f;

		private const float _rubberBandCoefficient = 0.55f;

		private const float _scrollStopDistance = 0.5f;

		private readonly SkinCenterDialogModel _dialogModel;

		private readonly BattlePassModel _battlePassModel;

		private readonly BattlePassAwardsModel _battlePassAwards;

		private readonly BattlePassRewardsModel _rewardsModel;

		private readonly SkinCenterBattlePassModel _skinCenterBattlePassModel;

		private readonly SkinCenterBattlePassViewModel _skinCenterBattlePassViewModel;

		private readonly BattlePassRewardInfo _rewardInfo;

		private readonly INow _now;

		private readonly TooltipMiniModel _tooltipMiniModel;

		private readonly UpdaterPool _updaterPool;

		private readonly BattlePassViewDescriptions _viewDescriptions;

		private readonly IComponentInstantiateContent<BattlePassRewardsPageView> _pageContent;

		private readonly IComponentInstantiateContent<BattlePassPageIndicatorView> _indicatorContent;

		private readonly IComponentInstantiateContent<BattlePassRewardView> _rewardContent;

		private readonly BattlePassRewardsView _view;

		private readonly List<IDisposableContent<BattlePassRewardsPageView>> _pages;

		private readonly List<IDisposableContent<BattlePassPageIndicatorView>> _indicators;

		private readonly List<IUpdater> _updaters;

		private readonly List<IUpdater> _tooltipUpdaters;

		private BattlePassDescription _battlePass;

		private RegisterDisposable _pagesDisposable;

		private float _scrollVelocity;

		private bool _wasDragging;

		private float _dragStartPosition;

		public BattlePassRewardsPagesUpdater(SkinCenterDialogModel dialogModel, BattlePassModel battlePassModel, BattlePassAwardsModel battlePassAwards, BattlePassRewardsModel rewardsModel, SkinCenterBattlePassModel skinCenterBattlePassModel, SkinCenterBattlePassViewModel skinCenterBattlePassViewModel, BattlePassRewardInfo rewardInfo, INow now, TooltipMiniModel tooltipMiniModel, UpdaterPool updaterPool, BattlePassViewDescriptions viewDescriptions, IComponentInstantiateContent<BattlePassRewardsPageView> pageContent, IComponentInstantiateContent<BattlePassPageIndicatorView> indicatorContent, IComponentInstantiateContent<BattlePassRewardView> rewardContent, BattlePassRewardsView view, IRegisterDisposable registerDisposable)
		{
		}

		public void Update()
		{
		}

		private void ScrollToSelectedReward(BattlePassDescription battlePass)
		{
		}

		private void Render()
		{
		}

		private void AddTooltipUpdaters(BattlePassRewardsPageView lastPage)
		{
		}

		private void UpdateIndicators()
		{
		}

		private void UpdateScroll()
		{
		}

		private float ApplyRubberBand(float position)
		{
			return 0f;
		}

		private float GetRubberBandOffset(float overflow)
		{
			return 0f;
		}

		private float GetTargetScrollPosition()
		{
			return 0f;
		}

		private void Clear()
		{
		}
	}
}
