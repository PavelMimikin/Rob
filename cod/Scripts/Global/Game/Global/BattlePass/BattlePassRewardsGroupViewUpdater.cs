using System.Collections.Generic;
using Content;
using Content.Disposable;
using Core;
using Core.Updater;
using Framework.Core.Now;
using Models.Models.BattlePass;
using Models.References.BattlePass;
using UnityEngine;

namespace Game.Global.BattlePass
{
	public class BattlePassRewardsGroupViewUpdater : IUpdater
	{
		private readonly BattlePassRewardsModel _rewardsModel;

		private readonly SkinCenterBattlePassModel _skinCenterBattlePassModel;

		private readonly SkinCenterBattlePassViewModel _skinCenterBattlePassViewModel;

		private readonly BattlePassRewardInfo _rewardInfo;

		private readonly BattlePassRewardType _type;

		private readonly int _pageIndex;

		private readonly INow _now;

		private readonly IComponentInstantiateContent<BattlePassRewardView> _rewardContent;

		private readonly RectTransform _container;

		private readonly List<IDisposableContent<BattlePassRewardView>> _rewardViews;

		private readonly List<BattlePassRewardId> _rewards;

		private BattlePassDescription _battlePass;

		private int _obtainedVersion;

		public BattlePassRewardsGroupViewUpdater(BattlePassRewardsModel rewardsModel, SkinCenterBattlePassModel skinCenterBattlePassModel, SkinCenterBattlePassViewModel skinCenterBattlePassViewModel, BattlePassRewardInfo rewardInfo, BattlePassRewardType type, int pageIndex, INow now, IComponentInstantiateContent<BattlePassRewardView> rewardContent, RectTransform container, IRegisterDisposable registerDisposable)
		{
		}

		public void Update()
		{
		}

		private void SetObtained()
		{
		}

		private void Render()
		{
		}

		private BattlePassRewardView.SizeState GetSizeFittingPageContainer(BattlePassRewardId reward)
		{
			return BattlePassRewardView.SizeState.Size1x1;
		}

		private void Clear()
		{
		}
	}
}
