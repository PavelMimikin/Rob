using Core.Updater;
using Game.Battle.Inputs;
using Game.Global.SkinCenter.UI.Views;
using Game.Global.UI.SkinCenter;
using Game.Shared.Models;
using UI;
using UnityEngine.InputSystem;

namespace Game.Global.BattlePass
{
	public class BattlePassInputUpdater : IUpdater
	{
		private readonly GlobalModel _globalModel;

		private readonly SkinCenterDialogModel _dialogModel;

		private readonly SkinCenterBattlePassModel _skinCenterBattlePassModel;

		private readonly SkinCenterBattlePassViewModel _skinCenterBattlePassViewModel;

		private readonly BattlePassPremiumDialogModel _premiumDialogModel;

		private readonly GlobalUISoundModel _uiSoundModel;

		private readonly BattlePassPurchaseRules _purchaseRules;

		private readonly PointerButtonDelayInputUpdater.TriggerMode _tooltipTriggerMode;

		private readonly SwipeView _swipeView;

		private readonly PointerButtonView _bannerMainRewardTooltipButton;

		private readonly PointerButtonView _cosmeticTooltipButton;

		private readonly IUpdater[] _updaters;

		public BattlePassInputUpdater(GlobalModel globalModel, SkinCenterDialogModel dialogModel, SkinCenterBattlePassModel skinCenterBattlePassModel, SkinCenterBattlePassViewModel skinCenterBattlePassViewModel, BattlePassPremiumDialogModel premiumDialogModel, GlobalUISoundModel uiSoundModel, BattlePassPurchaseRules purchaseRules, PointerButtonDelayInputUpdater.TriggerMode tooltipTriggerMode, InputAction useAction, InputAction clickAction, SkinCenterDialogView view)
		{
		}

		public void Update()
		{
		}

		private bool IsRewardsScrolling()
		{
			return false;
		}

		private void UpdateSwipe()
		{
		}

		private void UpdateTooltipInput(bool isActive, PointerButtonView button, InputModel input)
		{
		}

		private void OnOpenRewards()
		{
		}

		private void OnBannerRewardClicked(BattlePassRewardId reward)
		{
		}

		private void OnBuyPremium()
		{
		}

		private void OnBuyReward()
		{
		}

		private void OnShowRewardSkin()
		{
		}

		private void OnSexSwitch()
		{
		}

		private void OnArrowLeft()
		{
		}

		private void OnArrowRight()
		{
		}

		private void SwitchWeapon(int offset)
		{
		}

		private void OnPagesScrolled(int direction)
		{
		}

		private void OnPageIndicatorClicked(int pageIndex)
		{
		}

		private void OnRewardClicked(BattlePassRewardId reward)
		{
		}
	}
}
