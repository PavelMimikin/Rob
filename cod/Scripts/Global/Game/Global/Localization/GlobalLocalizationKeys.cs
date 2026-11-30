using ColorTheme;
using Game.Battle.BattleScreenContentDirectory.Localization;
using Game.Global.Clan;
using Game.Global.ContextActions;
using Game.Global.Payments;
using Game.Global.RegionUserNotification;
using Game.Global.SkinCenter.ViewDescriptions;
using Kefir.InspectorAttributes;
using UI;
using UnityEngine;
using UnityEngine.Localization;

namespace Game.Global.Localization
{
	public class GlobalLocalizationKeys : ScriptableObject
	{
		[SerializeField]
		public PaletteColor NotEnoughMoneyOnGreenBGColor;

		[SerializeField]
		public PaletteColor EnoughMoneyOnGreenBGColor;

		[SerializeField]
		public PaletteColor EnoughMoneyOnInactiveBGColor;

		[field: SerializeField]
		[field: Header("Side Menu Keys")]
		public SideMenuKeys SideMenuKeys { get; private set; }

		[field: SerializeField]
		[field: Header("Quit Screen Localization")]
		public QuitScreenLocalize QuitScreenLocalize { get; private set; }

		[field: SerializeField]
		public SettingsKeys SettingsKeys { get; private set; }

		[field: Header("Localizations assets")]
		[field: SerializeField]
		public FieldValidationLocalization FieldValidationLocalization { get; private set; }

		[field: SerializeField]
		public PopupNotificationKeys PopupNotificationKeys { get; private set; }

		[field: SerializeField]
		public ModalDialogLocalization ModalDialogLocalization { get; private set; }

		[field: SerializeField]
		public PartyLocalization PartyLocalization { get; private set; }

		[field: SerializeField]
		public RegionUserNotificationsLocalization RegionUserNotificationsLocalization { get; private set; }

		[field: SerializeField]
		public ClanLocalization ClanLocalization { get; private set; }

		[field: SerializeField]
		public SkinCenterLocalization SkinCenterLocalization { get; private set; }

		[field: SerializeField]
		public LocaleIdentifiersLocalization LocaleIdentifiersLocalization { get; private set; }

		[field: SerializeField]
		public ContextLocalization ContextLocalization { get; private set; }

		[field: SerializeField]
		public PaymentsLocalization PaymentsLocalization { get; private set; }

		[field: Header("Common keys")]
		[field: SerializeField]
		public LocalizedString Ok { get; private set; }

		[field: SerializeField]
		public LocalizedString Confirm { get; private set; }

		[field: SerializeField]
		public LocalizedString Clear { get; private set; }

		[field: SerializeField]
		public LocalizedString Cancel { get; private set; }

		[field: SerializeField]
		public LocalizedString Back { get; private set; }

		[field: SerializeField]
		public Text<Money, string>.ReadOnly ButtonWithPrice { get; private set; }

		[field: SerializeField]
		public LocalizedString SomethingWentWrong { get; private set; }

		[field: SerializeField]
		public LocalizedString UnableToPerformAction { get; private set; }

		[field: Header("Inventory keys")]
		[field: SerializeField]
		public LocalizedString InventorySplit { get; private set; }

		[field: SerializeField]
		public Text<int>.ReadOnly LockOnLocationHint { get; private set; }

		[field: SerializeField]
		public Text<int>.ReadOnly LockOnLocationHintShirt { get; private set; }

		[field: SerializeField]
		public Text LockByVendorHint { get; private set; }

		[field: Header("Appointment result localization")]
		[field: SerializeField]
		[field: TooltipIcon("В результате гвг отстояли бизнес", null)]
		public Text<LocalizedString> ObjectWinAppointment { get; private set; }

		[field: SerializeField]
		[field: TooltipIcon("В результате гвг захватили бизнес", null)]
		public Text<LocalizedString> ObjectWinAppointmentAddObject { get; private set; }

		[field: SerializeField]
		[field: TooltipIcon("В результате гвг не захватили чужой бизнес", null)]
		public Text<LocalizedString> ObjectLoseAppointment { get; private set; }

		[field: SerializeField]
		[field: TooltipIcon("В результате гвг потеряли свой бизнес", null)]
		public Text<LocalizedString> ObjectLoseAppointmentLoseObject { get; private set; }

		[field: SerializeField]
		[field: TooltipIcon("Забили стрелку на бесхозный объект и получили его без боя", null)]
		public Text<LocalizedString> ObjectNoAppointmentAddObject { get; private set; }

		[field: SerializeField]
		[field: TooltipIcon("В результате гвг отстояли сектор", null)]
		public Text<LocalizedString> SectorWinAppointment { get; private set; }

		[field: SerializeField]
		[field: TooltipIcon("В результате гвг захватили сектор", null)]
		public Text<LocalizedString> SectorWinAppointmentAddSector { get; private set; }

		[field: SerializeField]
		[field: TooltipIcon("В результате гвг не захватили чужой сектор", null)]
		public Text<LocalizedString> SectorLoseAppointment { get; private set; }

		[field: SerializeField]
		[field: TooltipIcon("В результате гвг потеряли свой сектор", null)]
		public Text<LocalizedString> SectorLoseAppointmentRemoveSector { get; private set; }

		[field: SerializeField]
		[field: TooltipIcon("Забили стрелку на бесхозный сектор и получили его без боя", null)]
		public Text<LocalizedString> SectorNoAppointmentAddSector { get; private set; }

		[field: Header("Vehicle result localization")]
		[field: SerializeField]
		public LocalizedString TrunkClearingHeader { get; private set; }

		[field: SerializeField]
		public LocalizedString TrunkClearingDescription { get; private set; }

		[field: Header("Auction")]
		[field: SerializeField]
		public LocalizedString AuctionTitle { get; private set; }

		[field: SerializeField]
		public Text AuctionDescription { get; private set; }

		[field: SerializeField]
		public Text<LocalizedString, int, int>.ReadOnly AuctionCatchyHint { get; private set; }

		[field: SerializeField]
		public LocalizedString AuctionPrimaryButton { get; private set; }

		[field: SerializeField]
		public LocalizedString AuctionLeftPanelHeader { get; private set; }

		[field: SerializeField]
		public LocalizedString AuctionLeftPanelText { get; private set; }

		[field: SerializeField]
		public LocalizedString AuctionRightPanelHeader { get; private set; }

		[field: SerializeField]
		public LocalizedString AuctionRightPanelText { get; private set; }

		[field: SerializeField]
		public LocalizedString AuctionIconPanelName { get; private set; }

		[field: SerializeField]
		public LocalizedString AuctionIconPanelLabel { get; private set; }

		[field: SerializeField]
		public Text<LocalizedString, long> ClanBetWin { get; private set; }

		[field: SerializeField]
		public Text<LocalizedString> ClanBetLose { get; private set; }

		[field: Header("Buy Settlement, Business / Conquest Sector")]
		[field: SerializeField]
		public LocalizedString TooltipBonusTitle { get; private set; }

		[field: SerializeField]
		public Text TooltipProfitLabel { get; private set; }

		[field: SerializeField]
		public Text<Money> TooltipProfitValue { get; private set; }

		[field: SerializeField]
		public Text TooltipProfitTaxesLabel { get; private set; }

		[field: SerializeField]
		public Text<int> TooltipProfitTaxesValue { get; private set; }

		[field: SerializeField]
		public Text TooltipLaunderingLabel { get; private set; }

		[field: SerializeField]
		public Text<Money> TooltipLaunderingValue { get; private set; }

		[field: SerializeField]
		public Text TooltipRateLabel { get; private set; }

		[field: SerializeField]
		public Text<MoneyFloat> TooltipRateValue { get; private set; }

		[field: SerializeField]
		public Text TooltipSpeedLabel { get; private set; }

		[field: SerializeField]
		public Text<int> TooltipSpeedValue { get; private set; }

		[field: Header("Unsorted")]
		[field: SerializeField]
		public LocalizedString SettlementTaxes { get; private set; }

		[field: SerializeField]
		public LocalizedString ClanTaxes { get; private set; }

		[field: SerializeField]
		public LocalizedString CopiedToSystemBuffer { get; private set; }

		[field: SerializeField]
		public LocalizedString SettlementAlreadyPurchased { get; private set; }

		[field: SerializeField]
		public LocalizedString OngoingPlaytestEnteringCityWithPartyIsUnavailable { get; private set; }

		[field: SerializeField]
		public LocalizedString OngoingPlaytestEnteringCityAsSoloIsUnavailable { get; private set; }

		[field: SerializeField]
		public Text HiddenInfoLabel { get; private set; }

		[field: SerializeField]
		public LocalizedString StreamerModeUnavailable { get; private set; }

		[field: Header("Pocket slots")]
		[field: SerializeField]
		public LocalizedString PocketMiniTooltipTitle { get; private set; }

		[field: SerializeField]
		public LocalizedString PocketMiniTooltipDescription { get; private set; }

		[field: Header("Empty mini tooltip description")]
		[field: SerializeField]
		public LocalizedString MiniTooltipDescription { get; private set; }

		[field: Header("Car bench slot")]
		[field: SerializeField]
		public LocalizedString CarBenchMiniTooltipTitle { get; private set; }

		[field: Header("Helicopter bench slot")]
		[field: SerializeField]
		public LocalizedString HelicopterBenchMiniTooltipTitle { get; private set; }
	}
}
