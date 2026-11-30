using System.Collections.Generic;
using System.Runtime.CompilerServices;
using ClientCore.ApplyDataUpdater;
using ClientCore.Models.DelayedResponsesModel;
using ClientCore.Time;
using Core;
using Game.Battle.Inputs;
using Game.Global.Analytics;
using Game.Global.Analytics.ClientEvents;
using Game.Global.BattlePass;
using Game.Global.Chat;
using Game.Global.Chat.BlackList;
using Game.Global.Cinematic;
using Game.Global.Clan.ClanBattleEnterDialog;
using Game.Global.Clan.ClanDialog;
using Game.Global.Clan.ClanInvitePopup;
using Game.Global.Clan.ClanSearch;
using Game.Global.Clan.ClanSettings;
using Game.Global.Clan.Model;
using Game.Global.Clan.PopupClan;
using Game.Global.Clan.RankDialog;
using Game.Global.Codex;
using Game.Global.Codex.Models;
using Game.Global.Debt;
using Game.Global.DeviceScreen;
using Game.Global.EpicOnlineServices;
using Game.Global.ImprisonmentYears;
using Game.Global.Inputs;
using Game.Global.Inventory.Reveal.Models;
using Game.Global.LandOwnership;
using Game.Global.Mail.Models;
using Game.Global.ModalDialog;
using Game.Global.Models;
using Game.Global.Models.Screens;
using Game.Global.Party;
using Game.Global.Party.Dialog;
using Game.Global.Payments;
using Game.Global.PlayerPrefsFile;
using Game.Global.PlotAlarm.Model;
using Game.Global.PoliceReinforcementInvitePopup;
using Game.Global.PopupNotificationDialog;
using Game.Global.ProcessingDialog;
using Game.Global.RegionUserNotification;
using Game.Global.Reputation;
using Game.Global.ServerShutdownNotifications;
using Game.Global.Settings;
using Game.Global.SettingsDialog;
using Game.Global.SkinCenter;
using Game.Global.SkinCenter.Model;
using Game.Global.Social;
using Game.Global.Sounds;
using Game.Global.StreamerMode;
using Game.Global.Tattoo.Dialog;
using Game.Global.TooltipMini;
using Game.Global.Tutorial;
using Game.Global.UI;
using Game.Global.UI.SkinCenter;
using Game.Global.Ui.SideMenu.Dialog;
using Game.Global.UserInited;
using Game.Global.VoiceChat;
using Game.Shared;
using Game.Shared.Models;
using Game.Steam;
using Inputs;
using Models.Data;
using Models.Models.Achievement;
using Models.Models.BattlePass;
using Models.Models.Coins;
using Models.Models.CustomizationVersionModel;
using Models.Models.ExpiringResource;
using Models.Models.PrimitiveModel;
using Models.Models.PublicId;
using Models.Models.RegionUserBattleRoom;
using Models.Models.RegionUserBuySettlement;
using Models.Models.RegionUserRealm;
using Models.Models.RegionUserSettlement;
using Models.Models.Rename;
using Models.Models.UsedTransactions;
using Models.Models.UserRegion;

namespace Game.Global
{
	public class GlobalModel
	{
		[CompilerGenerated]
		private readonly UserTimeModel _003CUserTimeModel_003Ek__BackingField;

		[CompilerGenerated]
		private readonly UserTimeModel _003CRegionUserTimeModel_003Ek__BackingField;

		[CompilerGenerated]
		private readonly IPrimitiveModel<bool> _003CUserIsRequesting_003Ek__BackingField;

		[CompilerGenerated]
		private readonly EndGameModel _003CEndGameModel_003Ek__BackingField;

		[CompilerGenerated]
		private readonly DeviceModel _003CDeviceModel_003Ek__BackingField;

		[CompilerGenerated]
		private readonly CursorLockModel _003CCursorLockModel_003Ek__BackingField;

		[CompilerGenerated]
		private readonly GlobalNotificationModel _003CGlobalNotificationModel_003Ek__BackingField;

		[CompilerGenerated]
		private readonly PersonalNotificationModel _003CPersonalNotificationModel_003Ek__BackingField;

		[CompilerGenerated]
		private readonly PlotAlarmNotificationModel _003CPlotAlarmNotificationModel_003Ek__BackingField;

		[CompilerGenerated]
		private readonly SensitivityModel _003CSensitivityModel_003Ek__BackingField;

		[CompilerGenerated]
		private readonly InBattleSettingsModel _003CInBattleSettingsModel_003Ek__BackingField;

		[CompilerGenerated]
		private readonly KeyboardMouseControlsSettingsModel _003CKeyboardMouseControlsSettingsModel_003Ek__BackingField;

		[CompilerGenerated]
		private readonly GlobalUISoundModel _003CUISoundModel_003Ek__BackingField;

		[CompilerGenerated]
		private readonly ModalDialogModel _003CModalDialogModel_003Ek__BackingField;

		[CompilerGenerated]
		private readonly PublicIdModel _003CPublicIdModel_003Ek__BackingField;

		[CompilerGenerated]
		private readonly RenameModel _003CRenameModel_003Ek__BackingField;

		[CompilerGenerated]
		private readonly IPrimitiveModel<long> _003CRenameCooldownEndTs_003Ek__BackingField;

		[CompilerGenerated]
		private readonly FactoriesModel _003CFactoriesModel_003Ek__BackingField;

		[CompilerGenerated]
		private readonly ScreensModel _003CScreensModel_003Ek__BackingField;

		[CompilerGenerated]
		private readonly SpaceSoundModel _003CSpaceSoundModel_003Ek__BackingField;

		[CompilerGenerated]
		private readonly UserRegionModel _003CUserRegionModel_003Ek__BackingField;

		[CompilerGenerated]
		private readonly RegionUserRealmModel _003CRealmModel_003Ek__BackingField;

		[CompilerGenerated]
		private readonly RegionUserSettlementModel _003CSettlementModel_003Ek__BackingField;

		[CompilerGenerated]
		private readonly PartyModel _003CPartyModel_003Ek__BackingField;

		[CompilerGenerated]
		private readonly ClanModel _003CClanModel_003Ek__BackingField;

		[CompilerGenerated]
		private readonly RealmBattleStateModel _003CRealmBattleStateModel_003Ek__BackingField;

		[CompilerGenerated]
		private readonly ICoinsReadonlyModel _003CCoinsModel_003Ek__BackingField;

		[CompilerGenerated]
		private readonly CoinsAccessModel _003CCoinsAccessModel_003Ek__BackingField;

		[CompilerGenerated]
		private readonly ICoinsReadonlyModel _003CCryptoCoinsModel_003Ek__BackingField;

		[CompilerGenerated]
		private readonly ICustomizationVersionModel _003CRegionUserCustomizationVersionModel_003Ek__BackingField;

		[CompilerGenerated]
		private readonly RegionUserBattleRoomModel _003CBattleRoomModel_003Ek__BackingField;

		[CompilerGenerated]
		private readonly IImprisonmentYearsReadonlyModel _003CImprisonmentYearsModel_003Ek__BackingField;

		[CompilerGenerated]
		private readonly DebtPaidByClientModel _003CUserDebtPaidModel_003Ek__BackingField;

		[CompilerGenerated]
		private readonly DebtPaidByClientModel _003CRegionUserDebtPaidModel_003Ek__BackingField;

		[CompilerGenerated]
		private readonly AchievementsModel _003CAchievementsModel_003Ek__BackingField;

		[CompilerGenerated]
		private readonly ServerShutdownScreenModel _003CServerShutdownTimeScreenModel_003Ek__BackingField;

		[CompilerGenerated]
		private readonly ProcessingScreenModel _003CProcessingScreenModel_003Ek__BackingField;

		[CompilerGenerated]
		private readonly IDelayedResponsesModel _003CRegionUserDelayedResponsesModel_003Ek__BackingField;

		[CompilerGenerated]
		private readonly SideMenuDialogScreenModel _003CSideMenuDialogScreenModel_003Ek__BackingField;

		[CompilerGenerated]
		private readonly PopupNotificationDialogModel _003CPopupNotificationDialogModel_003Ek__BackingField;

		[CompilerGenerated]
		private readonly PopupNotificationsModel _003CPopupNotificationsModel_003Ek__BackingField;

		[CompilerGenerated]
		private readonly SettingsDialogModel _003CSettingsDialogModel_003Ek__BackingField;

		[CompilerGenerated]
		private readonly SkinCenterDialogModel _003CCharacterCustomizationDialogModel_003Ek__BackingField;

		[CompilerGenerated]
		private readonly CodexDialogModel _003CCodexDialogModel_003Ek__BackingField;

		[CompilerGenerated]
		private readonly MailDialogModel _003CMailDialogModel_003Ek__BackingField;

		[CompilerGenerated]
		private readonly PartyManagerDialogModel _003CPartyManagerDialogModel_003Ek__BackingField;

		[CompilerGenerated]
		private readonly InviteToPartyIntentionModel _003CInviteToPartyIntentionModel_003Ek__BackingField;

		[CompilerGenerated]
		private readonly PopupClanDialogModel _003CPopupClanDialogModel_003Ek__BackingField;

		[CompilerGenerated]
		private readonly ClanDialogModel _003CClanDialogModel_003Ek__BackingField;

		[CompilerGenerated]
		private readonly ClanSettingsDialogModel _003CClanSettingsDialogModel_003Ek__BackingField;

		[CompilerGenerated]
		private readonly ClanSearchDialogModel _003CClanSearchDialogModel_003Ek__BackingField;

		[CompilerGenerated]
		private readonly ClanRankDialogModel _003CClanRankDialogModel_003Ek__BackingField;

		[CompilerGenerated]
		private readonly ClanInvitePopupModel _003CClanInvitePopupModel_003Ek__BackingField;

		[CompilerGenerated]
		private readonly PoliceReinforcementInvitePopupModel _003CPoliceReinforcementInvitePopupModel_003Ek__BackingField;

		[CompilerGenerated]
		private readonly ClanBattleEnterDialogModel _003CClanBattleEnterDialogModel_003Ek__BackingField;

		[CompilerGenerated]
		private readonly SkinCenterDialogModel _003CSkinCenterDialogModel_003Ek__BackingField;

		[CompilerGenerated]
		private readonly SkinCenterModel _003CRegionUserSkinCenterModel_003Ek__BackingField;

		[CompilerGenerated]
		private readonly ReputationDialogModel _003CReputationDialogModel_003Ek__BackingField;

		[CompilerGenerated]
		private readonly LandOwnershipDialogModel _003CLandOwnershipDialogModel_003Ek__BackingField;

		[CompilerGenerated]
		private readonly TattooUnlockDialogModel _003CTattooUnlockDialogModel_003Ek__BackingField;

		[CompilerGenerated]
		private readonly ImprisonmentAwardClaimStateModel _003CImprisonmentAwardClaimStateModel_003Ek__BackingField;

		[CompilerGenerated]
		private readonly GlobalInputHoldModel _003CInputHoldModel_003Ek__BackingField;

		[CompilerGenerated]
		private readonly PrimitiveModel<long> _003CUserCreationTs_003Ek__BackingField;

		[CompilerGenerated]
		private readonly BattlePassPointsModel _003CBattlePassPoints_003Ek__BackingField;

		[CompilerGenerated]
		private readonly BattlePassModel _003CBattlePass_003Ek__BackingField;

		[CompilerGenerated]
		private readonly BattlePassPremiumDialogModel _003CBattlePassPremiumDialogModel_003Ek__BackingField;

		public LoadingModel LoadingModel;

		[CompilerGenerated]
		private readonly RegionUserNotificationModel _003CRegionUserNotificationModel_003Ek__BackingField;

		[CompilerGenerated]
		private readonly RegionUserModel _003CRegionUserModel_003Ek__BackingField;

		[CompilerGenerated]
		private readonly ClanBattleAppointmentNotificationsModel _003CClanBattleAppointmentNotificationsModel_003Ek__BackingField;

		[CompilerGenerated]
		private readonly SettlementOwnersModel _003CSettlementOwnersModel_003Ek__BackingField;

		[CompilerGenerated]
		private readonly RealmInfoModel _003CRealmInfoModel_003Ek__BackingField;

		[CompilerGenerated]
		private readonly IRealmInfoSourceModel _003CRealmInfoSourceModel_003Ek__BackingField;

		[CompilerGenerated]
		private readonly ReceivedRequestsModel _003CReceivedRequestsModel_003Ek__BackingField;

		[CompilerGenerated]
		private readonly IntroCinematicModel _003CIntroCinematicModel_003Ek__BackingField;

		[CompilerGenerated]
		private readonly DisconnectInfoModel _003CDisconnectInfoModel_003Ek__BackingField;

		[CompilerGenerated]
		private readonly SkinsCheatStateModel _003CSkinsCheatStateModel_003Ek__BackingField;

		[CompilerGenerated]
		private readonly PlayerPrefsModel _003CPlayerPrefsModel_003Ek__BackingField;

		[CompilerGenerated]
		private readonly GlobalPlayerRoleModel _003CGlobalPlayerRoleModel_003Ek__BackingField;

		[CompilerGenerated]
		private readonly ConfiscationModel _003CConfiscationModel_003Ek__BackingField;

		[CompilerGenerated]
		private readonly ChatsModel _003CChatsModel_003Ek__BackingField;

		[CompilerGenerated]
		private readonly ChatRestrictionModel _003CChatRestrictionModel_003Ek__BackingField;

		[CompilerGenerated]
		private readonly ChatDialogModel _003CChatDialogModel_003Ek__BackingField;

		[CompilerGenerated]
		private readonly SocialModel _003CSocialModel_003Ek__BackingField;

		[CompilerGenerated]
		private readonly BlackListModel _003CBlackListModel_003Ek__BackingField;

		[CompilerGenerated]
		private readonly BadWordsFilterModel _003CBadWordsFilterModel_003Ek__BackingField;

		[CompilerGenerated]
		private readonly ChatSpamRules _003CChatSpamRules_003Ek__BackingField;

		[CompilerGenerated]
		private readonly BlackListDialogModel _003CBlackListDialog_003Ek__BackingField;

		[CompilerGenerated]
		private readonly SystemChatMessageSource _003CSystemChat_003Ek__BackingField;

		[CompilerGenerated]
		private readonly SystemChatMessageSource _003CSystemRulesChat_003Ek__BackingField;

		[CompilerGenerated]
		private readonly SystemChatMessageSource _003CClanBattleChat_003Ek__BackingField;

		[CompilerGenerated]
		private readonly DataPrivateChatMessageSource _003CPrivateReceivedChat_003Ek__BackingField;

		[CompilerGenerated]
		private readonly ExpiringResourceModel _003CUserChatCooldown_003Ek__BackingField;

		[CompilerGenerated]
		private readonly ExpiringResourceModel _003CRegionUserChatCooldown_003Ek__BackingField;

		[CompilerGenerated]
		private readonly ExpiringResourceModel _003CRealmChatCooldown_003Ek__BackingField;

		[CompilerGenerated]
		private readonly RegionUserExpiringResourcesModel _003CRegionUserExpiringResourcesModel_003Ek__BackingField;

		[CompilerGenerated]
		private readonly RegionsInfoModel _003CRegionsInfo_003Ek__BackingField;

		[CompilerGenerated]
		private readonly RegionClusterViewDescriptions _003CRegionClusterViewDescriptions_003Ek__BackingField;

		[CompilerGenerated]
		private readonly RealmsInfoModel _003CRealmsInfo_003Ek__BackingField;

		[CompilerGenerated]
		private readonly TutorialModel _003CTutorialModel_003Ek__BackingField;

		[CompilerGenerated]
		private readonly TutorialFinishDialogModel _003CTutorialFinishDialogModel_003Ek__BackingField;

		[CompilerGenerated]
		private readonly ClientCodexModel _003CClientCodexModel_003Ek__BackingField;

		[CompilerGenerated]
		private readonly IPrimitiveModel<bool> _003CIsClanBattleFound_003Ek__BackingField;

		[CompilerGenerated]
		private readonly TooltipMiniModel _003CTooltipMiniModel_003Ek__BackingField;

		[CompilerGenerated]
		private readonly ScopesLoadingModel _003CScopesLoadingModel_003Ek__BackingField;

		[CompilerGenerated]
		private readonly BattlePassContentLoadingModel _003CBattlePassContentLoadingModel_003Ek__BackingField;

		[CompilerGenerated]
		private readonly DeviceScreenModel _003CDeviceScreenModel_003Ek__BackingField;

		[CompilerGenerated]
		private readonly RegionUserBuySettlementModel _003CRegionUserBuySettlementModel_003Ek__BackingField;

		[CompilerGenerated]
		private readonly InputsEnabledModel _003CInputsEnabledModel_003Ek__BackingField;

		[CompilerGenerated]
		private readonly ISteamAdapter _003CSteamAdapter_003Ek__BackingField;

		[CompilerGenerated]
		private readonly PaymentsModel _003CPaymentsModel_003Ek__BackingField;

		[CompilerGenerated]
		private readonly EosGlobalModel _003CEosGlobalModel_003Ek__BackingField;

		[CompilerGenerated]
		private readonly AnalyticsGlobalModel _003CAnalyticsGlobalModel_003Ek__BackingField;

		[CompilerGenerated]
		private readonly ClientEventsAnalyticsModel _003CClientEventsAnalyticsStatusModel_003Ek__BackingField;

		[CompilerGenerated]
		private readonly VoiceChatGlobalModel _003CVoiceChatGlobalModel_003Ek__BackingField;

		[CompilerGenerated]
		private readonly ReliableNotificationsModel _003CReliableNotificationsModel_003Ek__BackingField;

		[CompilerGenerated]
		private readonly UsedTransactionsModel _003CUsedTransactionsModel_003Ek__BackingField;

		[CompilerGenerated]
		private readonly InventoryRevealModels _003CInventoryRevealModels_003Ek__BackingField;

		[CompilerGenerated]
		private readonly PresentationModel _003CPresentationModel_003Ek__BackingField;

		[CompilerGenerated]
		private readonly StreamerModeModel _003CStreamerModeModel_003Ek__BackingField;

		[CompilerGenerated]
		private readonly InputModel _003CSuicideInputModel_003Ek__BackingField;

		[CompilerGenerated]
		private readonly InputModel _003CInstantSurrenderToFedsInputModel_003Ek__BackingField;

		[CompilerGenerated]
		private readonly InputModel _003CHoldingSurrenderToFedsInputModel_003Ek__BackingField;

		[CompilerGenerated]
		private readonly InputModel _003CLeaveGameInputModel_003Ek__BackingField;

		[CompilerGenerated]
		private readonly InputModel _003COpenSettingsInputModel_003Ek__BackingField;

		[CompilerGenerated]
		private readonly InputModel _003COpenPartyInputModel_003Ek__BackingField;

		[CompilerGenerated]
		private readonly InputModel _003COpenClanInputModel_003Ek__BackingField;

		[CompilerGenerated]
		private readonly InputModel _003COpenHintsInputModel_003Ek__BackingField;

		[CompilerGenerated]
		private readonly InputModel _003COpenBuffInputModel_003Ek__BackingField;

		[CompilerGenerated]
		private readonly InputModel _003COpenCodexInputModel_003Ek__BackingField;

		[CompilerGenerated]
		private readonly InputModel _003COpenMailInputModel_003Ek__BackingField;

		[CompilerGenerated]
		private readonly InputModel _003COpenSideMenuInputModel_003Ek__BackingField;

		[CompilerGenerated]
		private readonly InputModel _003COpenSkinCenterInputModel_003Ek__BackingField;

		[CompilerGenerated]
		private readonly InputModel _003COpenReputationInputModel_003Ek__BackingField;

		[CompilerGenerated]
		private readonly InputModel _003COpenVendorDialogInputModel_003Ek__BackingField;

		[CompilerGenerated]
		private readonly InputModel _003COpenLandOwnershipInputModel_003Ek__BackingField;

		public bool IsNetworkStatusInProcess
		{
			get
			{
				return false;
			}
		}

		public UserTimeModel UserTimeModel
		{
			[CompilerGenerated]
			get
			{
				return _003CUserTimeModel_003Ek__BackingField;
			}
		}

		public UserTimeModel RegionUserTimeModel
		{
			[CompilerGenerated]
			get
			{
				return _003CRegionUserTimeModel_003Ek__BackingField;
			}
		}

		public IPrimitiveModel<bool> UserIsRequesting
		{
			[CompilerGenerated]
			get
			{
				return _003CUserIsRequesting_003Ek__BackingField;
			}
		}

		public EndGameModel EndGameModel
		{
			[CompilerGenerated]
			get
			{
				return _003CEndGameModel_003Ek__BackingField;
			}
		}

		public DeviceModel DeviceModel
		{
			[CompilerGenerated]
			get
			{
				return _003CDeviceModel_003Ek__BackingField;
			}
		}

		public CursorLockModel CursorLockModel
		{
			[CompilerGenerated]
			get
			{
				return _003CCursorLockModel_003Ek__BackingField;
			}
		}

		public GlobalNotificationModel GlobalNotificationModel
		{
			[CompilerGenerated]
			get
			{
				return _003CGlobalNotificationModel_003Ek__BackingField;
			}
		}

		public PersonalNotificationModel PersonalNotificationModel
		{
			[CompilerGenerated]
			get
			{
				return _003CPersonalNotificationModel_003Ek__BackingField;
			}
		}

		public PlotAlarmNotificationModel PlotAlarmNotificationModel
		{
			[CompilerGenerated]
			get
			{
				return _003CPlotAlarmNotificationModel_003Ek__BackingField;
			}
		}

		public SensitivityModel SensitivityModel
		{
			[CompilerGenerated]
			get
			{
				return _003CSensitivityModel_003Ek__BackingField;
			}
		}

		public InBattleSettingsModel InBattleSettingsModel
		{
			[CompilerGenerated]
			get
			{
				return _003CInBattleSettingsModel_003Ek__BackingField;
			}
		}

		public KeyboardMouseControlsSettingsModel KeyboardMouseControlsSettingsModel
		{
			[CompilerGenerated]
			get
			{
				return _003CKeyboardMouseControlsSettingsModel_003Ek__BackingField;
			}
		}

		public GlobalUISoundModel UISoundModel
		{
			[CompilerGenerated]
			get
			{
				return _003CUISoundModel_003Ek__BackingField;
			}
		}

		public ModalDialogModel ModalDialogModel
		{
			[CompilerGenerated]
			get
			{
				return _003CModalDialogModel_003Ek__BackingField;
			}
		}

		public PublicIdModel PublicIdModel
		{
			[CompilerGenerated]
			get
			{
				return _003CPublicIdModel_003Ek__BackingField;
			}
		}

		public RenameModel RenameModel
		{
			[CompilerGenerated]
			get
			{
				return _003CRenameModel_003Ek__BackingField;
			}
		}

		public IPrimitiveModel<long> RenameCooldownEndTs
		{
			[CompilerGenerated]
			get
			{
				return _003CRenameCooldownEndTs_003Ek__BackingField;
			}
		}

		public FactoriesModel FactoriesModel
		{
			[CompilerGenerated]
			get
			{
				return _003CFactoriesModel_003Ek__BackingField;
			}
		}

		public ScreensModel ScreensModel
		{
			[CompilerGenerated]
			get
			{
				return _003CScreensModel_003Ek__BackingField;
			}
		}

		public SpaceSoundModel SpaceSoundModel
		{
			[CompilerGenerated]
			get
			{
				return _003CSpaceSoundModel_003Ek__BackingField;
			}
		}

		public UserRegionModel UserRegionModel
		{
			[CompilerGenerated]
			get
			{
				return _003CUserRegionModel_003Ek__BackingField;
			}
		}

		public RegionUserRealmModel RealmModel
		{
			[CompilerGenerated]
			get
			{
				return _003CRealmModel_003Ek__BackingField;
			}
		}

		public RegionUserSettlementModel SettlementModel
		{
			[CompilerGenerated]
			get
			{
				return _003CSettlementModel_003Ek__BackingField;
			}
		}

		public PartyModel PartyModel
		{
			[CompilerGenerated]
			get
			{
				return _003CPartyModel_003Ek__BackingField;
			}
		}

		public ClanModel ClanModel
		{
			[CompilerGenerated]
			get
			{
				return _003CClanModel_003Ek__BackingField;
			}
		}

		public RealmBattleStateModel RealmBattleStateModel
		{
			[CompilerGenerated]
			get
			{
				return _003CRealmBattleStateModel_003Ek__BackingField;
			}
		}

		public ICoinsReadonlyModel CoinsModel
		{
			[CompilerGenerated]
			get
			{
				return _003CCoinsModel_003Ek__BackingField;
			}
		}

		public CoinsAccessModel CoinsAccessModel
		{
			[CompilerGenerated]
			get
			{
				return _003CCoinsAccessModel_003Ek__BackingField;
			}
		}

		public ICoinsReadonlyModel CryptoCoinsModel
		{
			[CompilerGenerated]
			get
			{
				return _003CCryptoCoinsModel_003Ek__BackingField;
			}
		}

		public ICustomizationVersionModel RegionUserCustomizationVersionModel
		{
			[CompilerGenerated]
			get
			{
				return _003CRegionUserCustomizationVersionModel_003Ek__BackingField;
			}
		}

		public RegionUserBattleRoomModel BattleRoomModel
		{
			[CompilerGenerated]
			get
			{
				return _003CBattleRoomModel_003Ek__BackingField;
			}
		}

		public IImprisonmentYearsReadonlyModel ImprisonmentYearsModel
		{
			[CompilerGenerated]
			get
			{
				return _003CImprisonmentYearsModel_003Ek__BackingField;
			}
		}

		public DebtPaidByClientModel UserDebtPaidModel
		{
			[CompilerGenerated]
			get
			{
				return _003CUserDebtPaidModel_003Ek__BackingField;
			}
		}

		public DebtPaidByClientModel RegionUserDebtPaidModel
		{
			[CompilerGenerated]
			get
			{
				return _003CRegionUserDebtPaidModel_003Ek__BackingField;
			}
		}

		public AchievementsModel AchievementsModel
		{
			[CompilerGenerated]
			get
			{
				return _003CAchievementsModel_003Ek__BackingField;
			}
		}

		public GameSetting GameSetting { get; set; }

		public AdvancedGameSettings AdvancedGameSettings { get; set; }

		public string SoundLanguage { get; set; }

		public ServerShutdownScreenModel ServerShutdownTimeScreenModel
		{
			[CompilerGenerated]
			get
			{
				return _003CServerShutdownTimeScreenModel_003Ek__BackingField;
			}
		}

		public ProcessingScreenModel ProcessingScreenModel
		{
			[CompilerGenerated]
			get
			{
				return _003CProcessingScreenModel_003Ek__BackingField;
			}
		}

		public IDelayedResponsesModel RegionUserDelayedResponsesModel
		{
			[CompilerGenerated]
			get
			{
				return _003CRegionUserDelayedResponsesModel_003Ek__BackingField;
			}
		}

		public SideMenuDialogScreenModel SideMenuDialogScreenModel
		{
			[CompilerGenerated]
			get
			{
				return _003CSideMenuDialogScreenModel_003Ek__BackingField;
			}
		}

		public PopupNotificationDialogModel PopupNotificationDialogModel
		{
			[CompilerGenerated]
			get
			{
				return _003CPopupNotificationDialogModel_003Ek__BackingField;
			}
		}

		public PopupNotificationsModel PopupNotificationsModel
		{
			[CompilerGenerated]
			get
			{
				return _003CPopupNotificationsModel_003Ek__BackingField;
			}
		}

		public SettingsDialogModel SettingsDialogModel
		{
			[CompilerGenerated]
			get
			{
				return _003CSettingsDialogModel_003Ek__BackingField;
			}
		}

		public SkinCenterDialogModel CharacterCustomizationDialogModel
		{
			[CompilerGenerated]
			get
			{
				return _003CCharacterCustomizationDialogModel_003Ek__BackingField;
			}
		}

		public CodexDialogModel CodexDialogModel
		{
			[CompilerGenerated]
			get
			{
				return _003CCodexDialogModel_003Ek__BackingField;
			}
		}

		public MailDialogModel MailDialogModel
		{
			[CompilerGenerated]
			get
			{
				return _003CMailDialogModel_003Ek__BackingField;
			}
		}

		public PartyManagerDialogModel PartyManagerDialogModel
		{
			[CompilerGenerated]
			get
			{
				return _003CPartyManagerDialogModel_003Ek__BackingField;
			}
		}

		public InviteToPartyIntentionModel InviteToPartyIntentionModel
		{
			[CompilerGenerated]
			get
			{
				return _003CInviteToPartyIntentionModel_003Ek__BackingField;
			}
		}

		public PopupClanDialogModel PopupClanDialogModel
		{
			[CompilerGenerated]
			get
			{
				return _003CPopupClanDialogModel_003Ek__BackingField;
			}
		}

		public ClanDialogModel ClanDialogModel
		{
			[CompilerGenerated]
			get
			{
				return _003CClanDialogModel_003Ek__BackingField;
			}
		}

		public ClanSettingsDialogModel ClanSettingsDialogModel
		{
			[CompilerGenerated]
			get
			{
				return _003CClanSettingsDialogModel_003Ek__BackingField;
			}
		}

		public ClanSearchDialogModel ClanSearchDialogModel
		{
			[CompilerGenerated]
			get
			{
				return _003CClanSearchDialogModel_003Ek__BackingField;
			}
		}

		public ClanRankDialogModel ClanRankDialogModel
		{
			[CompilerGenerated]
			get
			{
				return _003CClanRankDialogModel_003Ek__BackingField;
			}
		}

		public ClanInvitePopupModel ClanInvitePopupModel
		{
			[CompilerGenerated]
			get
			{
				return _003CClanInvitePopupModel_003Ek__BackingField;
			}
		}

		public PoliceReinforcementInvitePopupModel PoliceReinforcementInvitePopupModel
		{
			[CompilerGenerated]
			get
			{
				return _003CPoliceReinforcementInvitePopupModel_003Ek__BackingField;
			}
		}

		public ClanBattleEnterDialogModel ClanBattleEnterDialogModel
		{
			[CompilerGenerated]
			get
			{
				return _003CClanBattleEnterDialogModel_003Ek__BackingField;
			}
		}

		public SkinCenterDialogModel SkinCenterDialogModel
		{
			[CompilerGenerated]
			get
			{
				return _003CSkinCenterDialogModel_003Ek__BackingField;
			}
		}

		public SkinCenterModel RegionUserSkinCenterModel
		{
			[CompilerGenerated]
			get
			{
				return _003CRegionUserSkinCenterModel_003Ek__BackingField;
			}
		}

		public ReputationDialogModel ReputationDialogModel
		{
			[CompilerGenerated]
			get
			{
				return _003CReputationDialogModel_003Ek__BackingField;
			}
		}

		public LandOwnershipDialogModel LandOwnershipDialogModel
		{
			[CompilerGenerated]
			get
			{
				return _003CLandOwnershipDialogModel_003Ek__BackingField;
			}
		}

		public TattooUnlockDialogModel TattooUnlockDialogModel
		{
			[CompilerGenerated]
			get
			{
				return _003CTattooUnlockDialogModel_003Ek__BackingField;
			}
		}

		public ImprisonmentAwardClaimStateModel ImprisonmentAwardClaimStateModel
		{
			[CompilerGenerated]
			get
			{
				return _003CImprisonmentAwardClaimStateModel_003Ek__BackingField;
			}
		}

		public GlobalInputHoldModel InputHoldModel
		{
			[CompilerGenerated]
			get
			{
				return _003CInputHoldModel_003Ek__BackingField;
			}
		}

		public PrimitiveModel<long> UserCreationTs
		{
			[CompilerGenerated]
			get
			{
				return _003CUserCreationTs_003Ek__BackingField;
			}
		}

		public BattlePassPointsModel BattlePassPoints
		{
			[CompilerGenerated]
			get
			{
				return _003CBattlePassPoints_003Ek__BackingField;
			}
		}

		public BattlePassModel BattlePass
		{
			[CompilerGenerated]
			get
			{
				return _003CBattlePass_003Ek__BackingField;
			}
		}

		public BattlePassPremiumDialogModel BattlePassPremiumDialogModel
		{
			[CompilerGenerated]
			get
			{
				return _003CBattlePassPremiumDialogModel_003Ek__BackingField;
			}
		}

		public bool IsSelfSettlementAndSector
		{
			get
			{
				return false;
			}
		}

		public RegionUserNotificationModel RegionUserNotificationModel
		{
			[CompilerGenerated]
			get
			{
				return _003CRegionUserNotificationModel_003Ek__BackingField;
			}
		}

		public RegionUserModel RegionUserModel
		{
			[CompilerGenerated]
			get
			{
				return _003CRegionUserModel_003Ek__BackingField;
			}
		}

		public ClanBattleAppointmentNotificationsModel ClanBattleAppointmentNotificationsModel
		{
			[CompilerGenerated]
			get
			{
				return _003CClanBattleAppointmentNotificationsModel_003Ek__BackingField;
			}
		}

		public SettlementOwnersModel SettlementOwnersModel
		{
			[CompilerGenerated]
			get
			{
				return _003CSettlementOwnersModel_003Ek__BackingField;
			}
		}

		public RealmInfoModel RealmInfoModel
		{
			[CompilerGenerated]
			get
			{
				return _003CRealmInfoModel_003Ek__BackingField;
			}
		}

		public IRealmInfoSourceModel RealmInfoSourceModel
		{
			[CompilerGenerated]
			get
			{
				return _003CRealmInfoSourceModel_003Ek__BackingField;
			}
		}

		public ReceivedRequestsModel ReceivedRequestsModel
		{
			[CompilerGenerated]
			get
			{
				return _003CReceivedRequestsModel_003Ek__BackingField;
			}
		}

		public IntroCinematicModel IntroCinematicModel
		{
			[CompilerGenerated]
			get
			{
				return _003CIntroCinematicModel_003Ek__BackingField;
			}
		}

		public DisconnectInfoModel DisconnectInfoModel
		{
			[CompilerGenerated]
			get
			{
				return _003CDisconnectInfoModel_003Ek__BackingField;
			}
		}

		public SkinsCheatStateModel SkinsCheatStateModel
		{
			[CompilerGenerated]
			get
			{
				return _003CSkinsCheatStateModel_003Ek__BackingField;
			}
		}

		public PlayerPrefsModel PlayerPrefsModel
		{
			[CompilerGenerated]
			get
			{
				return _003CPlayerPrefsModel_003Ek__BackingField;
			}
		}

		public GlobalPlayerRoleModel GlobalPlayerRoleModel
		{
			[CompilerGenerated]
			get
			{
				return _003CGlobalPlayerRoleModel_003Ek__BackingField;
			}
		}

		public ConfiscationModel ConfiscationModel
		{
			[CompilerGenerated]
			get
			{
				return _003CConfiscationModel_003Ek__BackingField;
			}
		}

		public ChatsModel ChatsModel
		{
			[CompilerGenerated]
			get
			{
				return _003CChatsModel_003Ek__BackingField;
			}
		}

		public ChatRestrictionModel ChatRestrictionModel
		{
			[CompilerGenerated]
			get
			{
				return _003CChatRestrictionModel_003Ek__BackingField;
			}
		}

		public ChatDialogModel ChatDialogModel
		{
			[CompilerGenerated]
			get
			{
				return _003CChatDialogModel_003Ek__BackingField;
			}
		}

		public SocialModel SocialModel
		{
			[CompilerGenerated]
			get
			{
				return _003CSocialModel_003Ek__BackingField;
			}
		}

		public BlackListModel BlackListModel
		{
			[CompilerGenerated]
			get
			{
				return _003CBlackListModel_003Ek__BackingField;
			}
		}

		public BadWordsFilterModel BadWordsFilterModel
		{
			[CompilerGenerated]
			get
			{
				return _003CBadWordsFilterModel_003Ek__BackingField;
			}
		}

		public ChatSpamRules ChatSpamRules
		{
			[CompilerGenerated]
			get
			{
				return _003CChatSpamRules_003Ek__BackingField;
			}
		}

		public BlackListDialogModel BlackListDialog
		{
			[CompilerGenerated]
			get
			{
				return _003CBlackListDialog_003Ek__BackingField;
			}
		}

		public SystemChatMessageSource SystemChat
		{
			[CompilerGenerated]
			get
			{
				return _003CSystemChat_003Ek__BackingField;
			}
		}

		public SystemChatMessageSource SystemRulesChat
		{
			[CompilerGenerated]
			get
			{
				return _003CSystemRulesChat_003Ek__BackingField;
			}
		}

		public SystemChatMessageSource ClanBattleChat
		{
			[CompilerGenerated]
			get
			{
				return _003CClanBattleChat_003Ek__BackingField;
			}
		}

		public DataPrivateChatMessageSource PrivateReceivedChat
		{
			[CompilerGenerated]
			get
			{
				return _003CPrivateReceivedChat_003Ek__BackingField;
			}
		}

		public ExpiringResourceModel UserChatCooldown
		{
			[CompilerGenerated]
			get
			{
				return _003CUserChatCooldown_003Ek__BackingField;
			}
		}

		public ExpiringResourceModel RegionUserChatCooldown
		{
			[CompilerGenerated]
			get
			{
				return _003CRegionUserChatCooldown_003Ek__BackingField;
			}
		}

		public ExpiringResourceModel RealmChatCooldown
		{
			[CompilerGenerated]
			get
			{
				return _003CRealmChatCooldown_003Ek__BackingField;
			}
		}

		public RegionUserExpiringResourcesModel RegionUserExpiringResourcesModel
		{
			[CompilerGenerated]
			get
			{
				return _003CRegionUserExpiringResourcesModel_003Ek__BackingField;
			}
		}

		public RegionsInfoModel RegionsInfo
		{
			[CompilerGenerated]
			get
			{
				return _003CRegionsInfo_003Ek__BackingField;
			}
		}

		public RegionClusterViewDescriptions RegionClusterViewDescriptions
		{
			[CompilerGenerated]
			get
			{
				return _003CRegionClusterViewDescriptions_003Ek__BackingField;
			}
		}

		public RealmsInfoModel RealmsInfo
		{
			[CompilerGenerated]
			get
			{
				return _003CRealmsInfo_003Ek__BackingField;
			}
		}

		public TutorialModel TutorialModel
		{
			[CompilerGenerated]
			get
			{
				return _003CTutorialModel_003Ek__BackingField;
			}
		}

		public TutorialFinishDialogModel TutorialFinishDialogModel
		{
			[CompilerGenerated]
			get
			{
				return _003CTutorialFinishDialogModel_003Ek__BackingField;
			}
		}

		public ClientCodexModel ClientCodexModel
		{
			[CompilerGenerated]
			get
			{
				return _003CClientCodexModel_003Ek__BackingField;
			}
		}

		public IPrimitiveModel<bool> IsClanBattleFound
		{
			[CompilerGenerated]
			get
			{
				return _003CIsClanBattleFound_003Ek__BackingField;
			}
		}

		public TooltipMiniModel TooltipMiniModel
		{
			[CompilerGenerated]
			get
			{
				return _003CTooltipMiniModel_003Ek__BackingField;
			}
		}

		public ScopesLoadingModel ScopesLoadingModel
		{
			[CompilerGenerated]
			get
			{
				return _003CScopesLoadingModel_003Ek__BackingField;
			}
		}

		public BattlePassContentLoadingModel BattlePassContentLoadingModel
		{
			[CompilerGenerated]
			get
			{
				return _003CBattlePassContentLoadingModel_003Ek__BackingField;
			}
		}

		public DeviceScreenModel DeviceScreenModel
		{
			[CompilerGenerated]
			get
			{
				return _003CDeviceScreenModel_003Ek__BackingField;
			}
		}

		public RegionUserBuySettlementModel RegionUserBuySettlementModel
		{
			[CompilerGenerated]
			get
			{
				return _003CRegionUserBuySettlementModel_003Ek__BackingField;
			}
		}

		public InputsEnabledModel InputsEnabledModel
		{
			[CompilerGenerated]
			get
			{
				return _003CInputsEnabledModel_003Ek__BackingField;
			}
		}

		public ISteamAdapter SteamAdapter
		{
			[CompilerGenerated]
			get
			{
				return _003CSteamAdapter_003Ek__BackingField;
			}
		}

		public PaymentsModel PaymentsModel
		{
			[CompilerGenerated]
			get
			{
				return _003CPaymentsModel_003Ek__BackingField;
			}
		}

		public IPaymentsProcessor PaymentsProcessor { get; set; }

		public EosGlobalModel EosGlobalModel
		{
			[CompilerGenerated]
			get
			{
				return _003CEosGlobalModel_003Ek__BackingField;
			}
		}

		public AnalyticsGlobalModel AnalyticsGlobalModel
		{
			[CompilerGenerated]
			get
			{
				return _003CAnalyticsGlobalModel_003Ek__BackingField;
			}
		}

		public ClientEventsAnalyticsModel ClientEventsAnalyticsStatusModel
		{
			[CompilerGenerated]
			get
			{
				return _003CClientEventsAnalyticsStatusModel_003Ek__BackingField;
			}
		}

		public VoiceChatGlobalModel VoiceChatGlobalModel
		{
			[CompilerGenerated]
			get
			{
				return _003CVoiceChatGlobalModel_003Ek__BackingField;
			}
		}

		public ReliableNotificationsModel ReliableNotificationsModel
		{
			[CompilerGenerated]
			get
			{
				return _003CReliableNotificationsModel_003Ek__BackingField;
			}
		}

		public UsedTransactionsModel UsedTransactionsModel
		{
			[CompilerGenerated]
			get
			{
				return _003CUsedTransactionsModel_003Ek__BackingField;
			}
		}

		public InventoryRevealModels InventoryRevealModels
		{
			[CompilerGenerated]
			get
			{
				return _003CInventoryRevealModels_003Ek__BackingField;
			}
		}

		public PresentationModel PresentationModel
		{
			[CompilerGenerated]
			get
			{
				return _003CPresentationModel_003Ek__BackingField;
			}
		}

		public StreamerModeModel StreamerModeModel
		{
			[CompilerGenerated]
			get
			{
				return _003CStreamerModeModel_003Ek__BackingField;
			}
		}

		public InputModel SuicideInputModel
		{
			[CompilerGenerated]
			get
			{
				return _003CSuicideInputModel_003Ek__BackingField;
			}
		}

		public InputModel InstantSurrenderToFedsInputModel
		{
			[CompilerGenerated]
			get
			{
				return _003CInstantSurrenderToFedsInputModel_003Ek__BackingField;
			}
		}

		public InputModel HoldingSurrenderToFedsInputModel
		{
			[CompilerGenerated]
			get
			{
				return _003CHoldingSurrenderToFedsInputModel_003Ek__BackingField;
			}
		}

		public InputModel LeaveGameInputModel
		{
			[CompilerGenerated]
			get
			{
				return _003CLeaveGameInputModel_003Ek__BackingField;
			}
		}

		public InputModel OpenSettingsInputModel
		{
			[CompilerGenerated]
			get
			{
				return _003COpenSettingsInputModel_003Ek__BackingField;
			}
		}

		public InputModel OpenPartyInputModel
		{
			[CompilerGenerated]
			get
			{
				return _003COpenPartyInputModel_003Ek__BackingField;
			}
		}

		public InputModel OpenClanInputModel
		{
			[CompilerGenerated]
			get
			{
				return _003COpenClanInputModel_003Ek__BackingField;
			}
		}

		public InputModel OpenHintsInputModel
		{
			[CompilerGenerated]
			get
			{
				return _003COpenHintsInputModel_003Ek__BackingField;
			}
		}

		public InputModel OpenBuffInputModel
		{
			[CompilerGenerated]
			get
			{
				return _003COpenBuffInputModel_003Ek__BackingField;
			}
		}

		public InputModel OpenCodexInputModel
		{
			[CompilerGenerated]
			get
			{
				return _003COpenCodexInputModel_003Ek__BackingField;
			}
		}

		public InputModel OpenMailInputModel
		{
			[CompilerGenerated]
			get
			{
				return _003COpenMailInputModel_003Ek__BackingField;
			}
		}

		public InputModel OpenSideMenuInputModel
		{
			[CompilerGenerated]
			get
			{
				return _003COpenSideMenuInputModel_003Ek__BackingField;
			}
		}

		public InputModel OpenSkinCenterInputModel
		{
			[CompilerGenerated]
			get
			{
				return _003COpenSkinCenterInputModel_003Ek__BackingField;
			}
		}

		public InputModel OpenReputationInputModel
		{
			[CompilerGenerated]
			get
			{
				return _003COpenReputationInputModel_003Ek__BackingField;
			}
		}

		public InputModel OpenVendorDialogInputModel
		{
			[CompilerGenerated]
			get
			{
				return _003COpenVendorDialogInputModel_003Ek__BackingField;
			}
		}

		public InputModel OpenLandOwnershipInputModel
		{
			[CompilerGenerated]
			get
			{
				return _003COpenLandOwnershipInputModel_003Ek__BackingField;
			}
		}

		public GlobalModel(UserClientData userData, RegionUserClientData regionUserData, RealmInfoModel realmInfoModel, IRealmInfoSourceModel realmInfoSourceModel, RegionUserBattleRoomModel battleRoomModel, UserTimeModel userTimeModel, UserTimeModel regionUserTimeModel, InitedModel regionUserInitedModel, EndGameModel endGameModel, BuiltInScreenContent builtInScreenContent, DeviceModel deviceModel, CursorLockModel cursorLockModel, InputActions inputActions, ISteamAdapter steamAdapter, EosGlobalModel eosGlobalModel, LoadingModel loadingModel, AnalyticsGlobalModel analyticsGlobalModel, IReadOnlyDictionary<string, IReadOnlyList<string>> regionUrls)
		{
		}
	}
}
