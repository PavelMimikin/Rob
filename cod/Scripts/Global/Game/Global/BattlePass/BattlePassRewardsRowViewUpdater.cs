using System;
using System.Collections.Generic;
using Content;
using Content.Disposable;
using Core;
using Core.Updater;
using Framework.Core.Now;
using Game.Global.UI;
using Game.UI;
using Models.References.BattlePass;
using UnityEngine;

namespace Game.Global.BattlePass
{
	public class BattlePassRewardsRowViewUpdater : IUpdater
	{
		private readonly BattlePassRewardInfo _rewardInfo;

		private readonly Action<BattlePassDescription, List<BattlePassRewardId>> _fillRewards;

		private readonly INow _now;

		private readonly int _capacity;

		private readonly bool _isObtainedLast;

		private readonly bool _isAmountVisible;

		private readonly bool _isHighlighted;

		private readonly bool _isClickable;

		private readonly ClickableItemsModel<BattlePassRewardId> _rewardButtons;

		private readonly ClickableItemsModel<BattlePassRewardId> _moreRewardsButtons;

		private readonly PointerButtonsItemModel _tooltipItems;

		private readonly IComponentInstantiateContent<BattlePassRewardView> _rewardContent;

		private readonly IComponentInstantiateContent<BattlePassMoreRewardsView> _moreRewardsContent;

		private readonly RectTransform _container;

		private readonly List<BattlePassRewardId> _rewards;

		private readonly List<BattlePassRewardId> _orderedRewards;

		private readonly List<BattlePassRewardId> _shownRewards;

		private readonly List<IDisposableContent<BattlePassRewardView>> _views;

		private BattlePassDescription _battlePass;

		private int _obtainedVersion;

		private int _obtainedCount;

		private IDisposableContent<BattlePassMoreRewardsView> _moreRewards;

		private BattlePassRewardId _moreRewardsReward;

		private bool _isMoreRewardsButtonAdded;

		public BattlePassRewardsRowViewUpdater(BattlePassRewardInfo rewardInfo, Action<BattlePassDescription, List<BattlePassRewardId>> fillRewards, INow now, int capacity, bool isObtainedLast, bool isAmountVisible, bool isHighlighted, bool isClickable, ClickableItemsModel<BattlePassRewardId> rewardButtons, ClickableItemsModel<BattlePassRewardId> moreRewardsButtons, PointerButtonsItemModel tooltipItems, IComponentInstantiateContent<BattlePassRewardView> rewardContent, IComponentInstantiateContent<BattlePassMoreRewardsView> moreRewardsContent, RectTransform container, IRegisterDisposable registerDisposable)
		{
		}

		public void Update()
		{
		}

		private void Render()
		{
		}

		private void FillOrderedRewards()
		{
		}

		private void FillShownRewards()
		{
		}

		private bool IsObtainedCountChanged()
		{
			return false;
		}

		private int GetObtainedCount()
		{
			return 0;
		}

		private bool IsObtained(BattlePassRewardId reward)
		{
			return false;
		}

		private void Clear()
		{
		}
	}
}
