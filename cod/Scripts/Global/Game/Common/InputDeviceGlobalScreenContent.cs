using Content.ContentWrappers;
using Game.Global;
using Game.Global.BattlePass;
using Game.Global.Clan.ClanBattleEnterDialog;
using Game.Global.Clan.ClanDialog;
using Game.Global.Clan.ClanDialog.AppointmentsContainer;
using Game.Global.Clan.ClanSearch;
using Game.Global.Clan.ClanSettings;
using Game.Global.Clan.PopupClan;
using Game.Global.Codex.Views;
using Game.Global.LandOwnership;
using Game.Global.LandOwnership.Settlement;
using Game.Global.Mail.Views;
using Game.Global.ModalDialog;
using Game.Global.ModalDialog.Description;
using Game.Global.ModalDialog.DoubleInfoPanel;
using Game.Global.ModalDialog.IconInfoPanel;
using Game.Global.ModalDialog.LayoutItems;
using Game.Global.ModalDialog.TransferCoin;
using Game.Global.Notification;
using Game.Global.Party;
using Game.Global.PoliceReinforcementInvitePopup;
using Game.Global.PopupNotificationDialog;
using Game.Global.ProcessingDialog;
using Game.Global.RegionSwitch;
using Game.Global.Reputation;
using Game.Global.SkinCenter.UI.Views;
using Game.Global.SkinCenter.View;
using Game.Global.Tattoo.Dialog;
using Game.Global.TooltipMini;
using Game.Global.Tutorial;
using Game.Global.UI;
using Game.Global.UI.SkinCenter;
using Game.Global.UI.Tooltip;
using UI;
using UnityEngine;
using UnityEngine.AddressableAssets;

namespace Game.Common
{
	public abstract class InputDeviceGlobalScreenContent : ScriptableObject, ISerializationCallbackReceiver
	{
		[SerializeField]
		protected AssetReference _sideMenu;

		[SerializeField]
		private AssetReference _popupNotificationDialogView;

		[SerializeField]
		private AssetReference _policeReinforcementInvitePopupView;

		[SerializeField]
		private AssetReference _currencyPopupView;

		[SerializeField]
		private AssetReference _modalCatchyHintView;

		[SerializeField]
		private AssetReference _currenciesView;

		[SerializeField]
		private AssetReference _slotTooltipMiniView;

		[SerializeField]
		private AssetReference _personalNotificationView;

		[SerializeField]
		private AssetReference _percentBuffNotificationView;

		[SerializeField]
		private AssetReference _percentBuffView;

		[SerializeField]
		protected AssetReference _reputationDialogView;

		[Header("SettingsDialog")]
		[SerializeField]
		protected AssetReference _settingsDialogView;

		[SerializeField]
		protected AssetReference _settingsSoundTabView;

		[SerializeField]
		protected AssetReference _settingsControlsTabView;

		[SerializeField]
		protected AssetReference _settingsSocialTabView;

		[SerializeField]
		protected AssetReference _settingsOtherTabView;

		[Header("ModalDialog")]
		[SerializeField]
		private AssetReference _modalDialogView;

		[SerializeField]
		private AssetReference _modalDialogDescription;

		[SerializeField]
		private AssetReference _modalDialogSlider;

		[SerializeField]
		private AssetReference _modalDialogSliderInputField;

		[SerializeField]
		private AssetReference _modalDialogSliderMinMax;

		[SerializeField]
		private AssetReference _modalDialogSliderTime;

		[SerializeField]
		private AssetReference _textFieldMoney;

		[SerializeField]
		private AssetReference _textField;

		[SerializeField]
		private AssetReference _modalIconInfoPanel;

		[SerializeField]
		private AssetReference _modalDoubleInfoPanel;

		[SerializeField]
		private AssetReference _radioGroupView;

		[SerializeField]
		private AssetReference _regionEntryView;

		[SerializeField]
		private AssetReference _regionSwitchListView;

		[SerializeField]
		private AssetReference _modalLayoutItemsView;

		[SerializeField]
		private AssetReference _modalLayoutItemView;

		[Header("Tooltip")]
		[SerializeField]
		protected AssetReference _itemTooltipView;

		[Header("Party")]
		[SerializeField]
		protected AssetReference _partyManagerDialogView;

		[SerializeField]
		protected AssetReference _partyFriendLineView;

		[SerializeField]
		private AssetReference _partyMemberPanels;

		[Header("Codex & Tutorial")]
		[SerializeField]
		private AssetReference _personalCodexNotificationView;

		[SerializeField]
		private AssetReference _codexPageModalHintView;

		[SerializeField]
		private AssetReference _codexDialogView;

		[SerializeField]
		private AssetReference _codexPageElementView;

		[SerializeField]
		private AssetReference _codexBuffsPageElementView;

		[SerializeField]
		private AssetReference _tutorialFinishDialogView;

		[Header("LandOwnership")]
		[SerializeField]
		private AssetReference _landOwnershipDialogView;

		[SerializeField]
		private AssetReference _settlementCardView;

		[Header("Mail")]
		[SerializeField]
		private AssetReference _mailDialogView;

		[SerializeField]
		private AssetReference _logDateView;

		[SerializeField]
		private AssetReference _mailDialogErrorLabelView;

		[SerializeField]
		private AssetReference _mailDialogItemView;

		[SerializeField]
		private AssetReference _mailDialogSelectedItemView;

		[SerializeField]
		private AssetReference _mailDialogListItemView;

		[SerializeField]
		private AssetReference _mailDialogMoreItemsView;

		[Header("Clan")]
		[SerializeField]
		protected AssetReference _clanDialogView;

		[SerializeField]
		protected AssetReference _clanSettingsDialogView;

		[SerializeField]
		protected AssetReference _clanSearchDialogView;

		[SerializeField]
		protected AssetReference _clanRankDialogView;

		[SerializeField]
		protected AssetReference _clanInvitePopupView;

		[SerializeField]
		private AssetReference _clanBattleEnterDialogView;

		[SerializeField]
		private AssetReference _clanMemberLineView;

		[SerializeField]
		private AssetReference _clanRequestLineView;

		[SerializeField]
		private AssetReference _clanSearchLineView;

		[SerializeField]
		private AssetReference _clanProtectionLineView;

		[SerializeField]
		private AssetReference _clanShowdownLineView;

		[SerializeField]
		private AssetReference _clanBetLineView;

		[SerializeField]
		private AssetReference _popupClanDialogView;

		[Header("Reputation")]
		[SerializeField]
		private AssetReference _reputationRewardView;

		[SerializeField]
		private AssetReference _reputationBigRewardView;

		[Header("Tattoo")]
		[SerializeField]
		private AssetReference _tattooUnlockDialogView;

		[Header("Payments")]
		[SerializeField]
		private AssetReference _processingDialogView;

		[Header("SkinCenter")]
		[SerializeField]
		protected AssetReference _skinCenterDialogView;

		[SerializeField]
		private AssetReference _skinCenterItemView;

		[SerializeField]
		private AssetReference _skinCenterColorView;

		[SerializeField]
		private AssetReference _skinCenterCoinsPackView;

		[SerializeField]
		private AssetReference _skinCenterShopPackView;

		[SerializeField]
		private AssetReference _skinCenterSetPackView;

		[SerializeField]
		private AssetReference _skinCenterPackPreviewItemView;

		[SerializeField]
		private AssetReference _battlePassRewardView;

		[SerializeField]
		private AssetReference _battlePassMoreRewardsView;

		[SerializeField]
		private AssetReference _battlePassRewardsPageView;

		[SerializeField]
		private AssetReference _battlePassPageIndicatorView;

		[SerializeField]
		private AssetReference _battlePassPremiumDialogView;

		[SerializeField]
		private AssetReference _personalShopPackNotificationView;

		public CachedLoadedComponentContent<ModalDialogView> ModalDialogView { get; private set; }

		public CachedLoadedComponentContent<ItemTooltipView> ItemTooltipView { get; private set; }

		public PooledLoadedComponentContent<ModalDescriptionView> ModalDialogDescription { get; private set; }

		public PooledLoadedComponentContent<Game.Global.ModalDialog.SliderView> ModalDialogSlider { get; private set; }

		public PooledLoadedComponentContent<SliderInputFieldView> ModalDialogSliderInputField { get; private set; }

		public PooledLoadedComponentContent<MinMaxSliderView> ModalMinMaxSlider { get; private set; }

		public PooledLoadedComponentContent<TimeSliderView> ModalSliderTime { get; private set; }

		public PooledLoadedComponentContent<ModalTransferCoinView> TextFieldMoney { get; private set; }

		public PooledLoadedComponentContent<InputFieldWithErrorView> TextField { get; private set; }

		public PooledLoadedComponentContent<ModalIconInfoPanelView> ModalIconInfoPanel { get; private set; }

		public PooledLoadedComponentContent<ModalDoubleInfoPanelView> ModalDoubleInfoPanel { get; private set; }

		public PooledLoadedComponentContent<LayoutItemsModalDialogView> ModalLayoutItemsView { get; private set; }

		public PooledLoadedComponentContent<ItemLayoutDialogView> ModalLayoutItemView { get; private set; }

		public CachedLoadedComponentContent<PopupNotificationDialogView> PopupNotificationDialogView { get; private set; }

		public CachedLoadedComponentContent<PoliceReinforcementInvitePopupView> PoliceReinforcementInvitePopupView { get; private set; }

		public CachedLoadedComponentContent<CodexDialogView> CodexDialogView { get; private set; }

		public PooledLoadedComponentContent<CodexPageElementView> CodexPageElementView { get; private set; }

		public PooledLoadedComponentContent<CodexBuffPageElementView> CodexBuffPageElementView { get; private set; }

		public CachedLoadedComponentContent<TutorialFinishDialogView> TutorialFinishDialogView { get; private set; }

		public CachedLoadedComponentContent<LandOwnershipDialogView> LandOwnershipDialogView { get; private set; }

		public PooledLoadedComponentContent<SettlementCardView> SettlementCardView { get; private set; }

		public CachedLoadedComponentContent<MailDialogView> MailDialogView { get; private set; }

		public PooledLoadedComponentContent<LogDateView> LogDateView { get; private set; }

		public PooledLoadedComponentContent<MailDialogErrorLabelView> MailDialogErrorLabelView { get; private set; }

		public PooledLoadedComponentContent<MailDialogItemView> MailDialogItemView { get; private set; }

		public PooledLoadedComponentContent<MailDialogItemView> MailDialogSelectedItemView { get; private set; }

		public PooledLoadedComponentContent<MailDialogListItemView> MailDialogListItemView { get; private set; }

		public PooledLoadedComponentContent<MailDialogMoreItemsView> MailDialogMoreItemsView { get; private set; }

		public CachedLoadedComponentContent<PopupClanDialogView> PopupClanDialogView { get; private set; }

		public PooledLoadedComponentContent<ClanParticipantLineView> ClanMemberLineView { get; private set; }

		public PooledLoadedComponentContent<ClanRequestLineView> ClanRequestLineView { get; private set; }

		public PooledLoadedComponentContent<ClanSearchLineView> ClanSearchLineView { get; private set; }

		public PooledLoadedComponentContent<ClanProtectionLineView> ClanProtectionLineView { get; private set; }

		public PooledLoadedComponentContent<ClanShowdownLineView> ClanShowdownLineView { get; private set; }

		public PooledLoadedComponentContent<ClanBetLineView> ClanBetLineView { get; private set; }

		public CachedLoadedComponentContent<PartyMemberPanelsView> PartyMemberPanels { get; private set; }

		public CachedLoadedComponentContent<ClanBattleEnterDialogView> ClanBattleEnterDialogView { get; private set; }

		public PooledLoadedComponentContent<ReputationRewardView> ReputationRewardView { get; private set; }

		public PooledLoadedComponentContent<ReputationRewardView> ReputationBigRewardView { get; private set; }

		public CachedLoadedComponentContent<TattooUnlockDialogView> TattooUnlockDialogView { get; private set; }

		public CachedLoadedComponentContent<ProcessingDialogView> ProcessingDialogView { get; private set; }

		public PooledLoadedComponentContent<SkinCenterItemView> SkinCenterItemView { get; private set; }

		public PooledLoadedComponentContent<SkinCenterColorView> SkinCenterColorView { get; private set; }

		public PooledLoadedComponentContent<SkinCenterCoinsPackView> SkinCenterCoinsPackView { get; private set; }

		public PooledLoadedComponentContent<SkinCenterShopPackView> SkinCenterShopPackView { get; private set; }

		public PooledLoadedComponentContent<SkinCenterSetPackView> SkinCenterSetPackView { get; private set; }

		public PooledLoadedComponentContent<SkinCenterPackPreviewItemView> SkinCenterPackPreviewItemView { get; private set; }

		public PooledLoadedComponentContent<BattlePassRewardView> BattlePassRewardView { get; private set; }

		public PooledLoadedComponentContent<BattlePassMoreRewardsView> BattlePassMoreRewardsView { get; private set; }

		public PooledLoadedComponentContent<BattlePassRewardsPageView> BattlePassRewardsPageView { get; private set; }

		public PooledLoadedComponentContent<BattlePassPageIndicatorView> BattlePassPageIndicatorView { get; private set; }

		public CachedLoadedComponentContent<BattlePassPremiumDialogView> BattlePassPremiumDialogView { get; private set; }

		public PooledLoadedComponentContent<ResourcePopupView> CurrencyPopupView { get; private set; }

		public PooledLoadedComponentContent<CodexPageView> CodexPageModalHintView { get; private set; }

		public PooledLoadedComponentContent<ModalDescriptionView> ModalCatchyHintView { get; private set; }

		public LoadedComponentContent<CurrenciesView> CurrenciesView { get; private set; }

		public CachedLoadedComponentContent<SlotTooltipMiniView> SlotTooltipMiniView { get; private set; }

		public PooledLoadedComponentContent<PersonalNotificationView> PersonalNotificationView { get; private set; }

		public PooledLoadedComponentContent<PersonalNotificationView> PersonalCodexNotificationView { get; private set; }

		public PooledLoadedComponentContent<PersonalNotificationView> PersonalShopPackNotificationView { get; private set; }

		public PooledLoadedComponentContent<PercentBuffNotificationView> PercentBuffNotificationView { get; private set; }

		public PooledLoadedComponentContent<PercentBuffView> PercentBuffView { get; private set; }

		public PooledLoadedComponentContent<RadioGroupView> RadioGroupView { get; private set; }

		public PooledLoadedComponentContent<RegionEntryView> RegionEntryView { get; private set; }

		public PooledLoadedComponentContent<RegionSwitchListView> RegionSwitchListView { get; private set; }

		public void OnBeforeSerialize()
		{
		}

		public void OnAfterDeserialize()
		{
		}

		protected virtual void InnerOnAfterDeserialize()
		{
		}
	}
}
