using System.Collections.Generic;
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

namespace Game.Global;

public class GlobalModel
{
	public LoadingModel LoadingModel;

	public bool IsNetworkStatusInProcess => false;

	public UserTimeModel UserTimeModel { get; }

	public UserTimeModel RegionUserTimeModel { get; }

	public IPrimitiveModel<bool> UserIsRequesting { get; }

	public EndGameModel EndGameModel { get; }

	public DeviceModel DeviceModel { get; }

	public CursorLockModel CursorLockModel { get; }

	public GlobalNotificationModel GlobalNotificationModel { get; }

	public PersonalNotificationModel PersonalNotificationModel { get; }

	public PlotAlarmNotificationModel PlotAlarmNotificationModel { get; }

	public SensitivityModel SensitivityModel { get; }

	public InBattleSettingsModel InBattleSettingsModel { get; }

	public KeyboardMouseControlsSettingsModel KeyboardMouseControlsSettingsModel { get; }

	public GlobalUISoundModel UISoundModel { get; }

	public ModalDialogModel ModalDialogModel { get; }

	public PublicIdModel PublicIdModel { get; }

	public RenameModel RenameModel { get; }

	public IPrimitiveModel<long> RenameCooldownEndTs { get; }

	public FactoriesModel FactoriesModel { get; }

	public ScreensModel ScreensModel { get; }

	public SpaceSoundModel SpaceSoundModel { get; }

	public UserRegionModel UserRegionModel { get; }

	public RegionUserRealmModel RealmModel { get; }

	public RegionUserSettlementModel SettlementModel { get; }

	public PartyModel PartyModel { get; }

	public ClanModel ClanModel { get; }

	public RealmBattleStateModel RealmBattleStateModel { get; }

	public ICoinsReadonlyModel CoinsModel { get; }

	public CoinsAccessModel CoinsAccessModel { get; }

	public ICoinsReadonlyModel CryptoCoinsModel { get; }

	public ICustomizationVersionModel RegionUserCustomizationVersionModel { get; }

	public RegionUserBattleRoomModel BattleRoomModel { get; }

	public IImprisonmentYearsReadonlyModel ImprisonmentYearsModel { get; }

	public DebtPaidByClientModel UserDebtPaidModel { get; }

	public DebtPaidByClientModel RegionUserDebtPaidModel { get; }

	public AchievementsModel AchievementsModel { get; }

	public GameSetting GameSetting { get; set; }

	public AdvancedGameSettings AdvancedGameSettings { get; set; }

	public string SoundLanguage { get; set; }

	public ServerShutdownScreenModel ServerShutdownTimeScreenModel { get; }

	public ProcessingScreenModel ProcessingScreenModel { get; }

	public IDelayedResponsesModel RegionUserDelayedResponsesModel { get; }

	public SideMenuDialogScreenModel SideMenuDialogScreenModel { get; }

	public PopupNotificationDialogModel PopupNotificationDialogModel { get; }

	public PopupNotificationsModel PopupNotificationsModel { get; }

	public SettingsDialogModel SettingsDialogModel { get; }

	public SkinCenterDialogModel CharacterCustomizationDialogModel { get; }

	public CodexDialogModel CodexDialogModel { get; }

	public MailDialogModel MailDialogModel { get; }

	public PartyManagerDialogModel PartyManagerDialogModel { get; }

	public InviteToPartyIntentionModel InviteToPartyIntentionModel { get; }

	public PopupClanDialogModel PopupClanDialogModel { get; }

	public ClanDialogModel ClanDialogModel { get; }

	public ClanSettingsDialogModel ClanSettingsDialogModel { get; }

	public ClanSearchDialogModel ClanSearchDialogModel { get; }

	public ClanRankDialogModel ClanRankDialogModel { get; }

	public ClanInvitePopupModel ClanInvitePopupModel { get; }

	public PoliceReinforcementInvitePopupModel PoliceReinforcementInvitePopupModel { get; }

	public ClanBattleEnterDialogModel ClanBattleEnterDialogModel { get; }

	public SkinCenterDialogModel SkinCenterDialogModel { get; }

	public SkinCenterModel RegionUserSkinCenterModel { get; }

	public ReputationDialogModel ReputationDialogModel { get; }

	public LandOwnershipDialogModel LandOwnershipDialogModel { get; }

	public TattooUnlockDialogModel TattooUnlockDialogModel { get; }

	public ImprisonmentAwardClaimStateModel ImprisonmentAwardClaimStateModel { get; }

	public GlobalInputHoldModel InputHoldModel { get; }

	public PrimitiveModel<long> UserCreationTs { get; }

	public BattlePassPointsModel BattlePassPoints { get; }

	public BattlePassModel BattlePass { get; }

	public BattlePassPremiumDialogModel BattlePassPremiumDialogModel { get; }

	public bool IsSelfSettlementAndSector => false;

	public RegionUserNotificationModel RegionUserNotificationModel { get; }

	public RegionUserModel RegionUserModel { get; }

	public ClanBattleAppointmentNotificationsModel ClanBattleAppointmentNotificationsModel { get; }

	public SettlementOwnersModel SettlementOwnersModel { get; }

	public RealmInfoModel RealmInfoModel { get; }

	public IRealmInfoSourceModel RealmInfoSourceModel { get; }

	public ReceivedRequestsModel ReceivedRequestsModel { get; }

	public IntroCinematicModel IntroCinematicModel { get; }

	public DisconnectInfoModel DisconnectInfoModel { get; }

	public SkinsCheatStateModel SkinsCheatStateModel { get; }

	public PlayerPrefsModel PlayerPrefsModel { get; }

	public GlobalPlayerRoleModel GlobalPlayerRoleModel { get; }

	public ConfiscationModel ConfiscationModel { get; }

	public ChatsModel ChatsModel { get; }

	public ChatRestrictionModel ChatRestrictionModel { get; }

	public ChatDialogModel ChatDialogModel { get; }

	public SocialModel SocialModel { get; }

	public BlackListModel BlackListModel { get; }

	public BadWordsFilterModel BadWordsFilterModel { get; }

	public ChatSpamRules ChatSpamRules { get; }

	public BlackListDialogModel BlackListDialog { get; }

	public SystemChatMessageSource SystemChat { get; }

	public SystemChatMessageSource SystemRulesChat { get; }

	public SystemChatMessageSource ClanBattleChat { get; }

	public DataPrivateChatMessageSource PrivateReceivedChat { get; }

	public ExpiringResourceModel UserChatCooldown { get; }

	public ExpiringResourceModel RegionUserChatCooldown { get; }

	public ExpiringResourceModel RealmChatCooldown { get; }

	public RegionUserExpiringResourcesModel RegionUserExpiringResourcesModel { get; }

	public RegionsInfoModel RegionsInfo { get; }

	public RegionClusterViewDescriptions RegionClusterViewDescriptions { get; }

	public RealmsInfoModel RealmsInfo { get; }

	public TutorialModel TutorialModel { get; }

	public TutorialFinishDialogModel TutorialFinishDialogModel { get; }

	public ClientCodexModel ClientCodexModel { get; }

	public IPrimitiveModel<bool> IsClanBattleFound { get; }

	public TooltipMiniModel TooltipMiniModel { get; }

	public ScopesLoadingModel ScopesLoadingModel { get; }

	public BattlePassContentLoadingModel BattlePassContentLoadingModel { get; }

	public DeviceScreenModel DeviceScreenModel { get; }

	public RegionUserBuySettlementModel RegionUserBuySettlementModel { get; }

	public InputsEnabledModel InputsEnabledModel { get; }

	public ISteamAdapter SteamAdapter { get; }

	public PaymentsModel PaymentsModel { get; }

	public IPaymentsProcessor PaymentsProcessor { get; set; }

	public EosGlobalModel EosGlobalModel { get; }

	public AnalyticsGlobalModel AnalyticsGlobalModel { get; }

	public ClientEventsAnalyticsModel ClientEventsAnalyticsStatusModel { get; }

	public VoiceChatGlobalModel VoiceChatGlobalModel { get; }

	public ReliableNotificationsModel ReliableNotificationsModel { get; }

	public UsedTransactionsModel UsedTransactionsModel { get; }

	public InventoryRevealModels InventoryRevealModels { get; }

	public PresentationModel PresentationModel { get; }

	public StreamerModeModel StreamerModeModel { get; }

	public InputModel SuicideInputModel { get; }

	public InputModel InstantSurrenderToFedsInputModel { get; }

	public InputModel HoldingSurrenderToFedsInputModel { get; }

	public InputModel LeaveGameInputModel { get; }

	public InputModel OpenSettingsInputModel { get; }

	public InputModel OpenPartyInputModel { get; }

	public InputModel OpenClanInputModel { get; }

	public InputModel OpenHintsInputModel { get; }

	public InputModel OpenBuffInputModel { get; }

	public InputModel OpenCodexInputModel { get; }

	public InputModel OpenMailInputModel { get; }

	public InputModel OpenSideMenuInputModel { get; }

	public InputModel OpenSkinCenterInputModel { get; }

	public InputModel OpenReputationInputModel { get; }

	public InputModel OpenVendorDialogInputModel { get; }

	public InputModel OpenLandOwnershipInputModel { get; }

	public GlobalModel(UserClientData userData, RegionUserClientData regionUserData, RealmInfoModel realmInfoModel, IRealmInfoSourceModel realmInfoSourceModel, RegionUserBattleRoomModel battleRoomModel, UserTimeModel userTimeModel, UserTimeModel regionUserTimeModel, InitedModel regionUserInitedModel, EndGameModel endGameModel, BuiltInScreenContent builtInScreenContent, DeviceModel deviceModel, CursorLockModel cursorLockModel, InputActions inputActions, ISteamAdapter steamAdapter, EosGlobalModel eosGlobalModel, LoadingModel loadingModel, AnalyticsGlobalModel analyticsGlobalModel, IReadOnlyDictionary<string, IReadOnlyList<string>> regionUrls)
	{
	}
}
