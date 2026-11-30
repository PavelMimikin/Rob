using Game.Battle.ClanBattle;
using Game.Battle.Entities.Helicopter.Views;
using Game.Battle.HoldingCell;
using Game.Battle.Inventory;
using Game.Battle.KillLogs;
using Game.Battle.Map;
using Game.Battle.NetStats;
using Game.Battle.Radio;
using Game.Battle.Ui.Aim;
using Game.Battle.Ui.Alarm;
using Game.Battle.Ui.CargoUi;
using Game.Battle.Ui.CloseRoom;
using Game.Battle.Ui.HUD;
using Game.Battle.Ui.HUD.Compass;
using Game.Battle.Ui.LocationName;
using Game.Battle.Ui.Stamina;
using Game.Battle.Ui.Surrender;
using Game.Battle.VoiceChat;
using Game.Global.Chat;
using Game.Global.Clan.ClanShowdown;
using Game.Global.PopupNotificationDialog;
using Game.Global.Prison;
using Game.Global.UI;
using Game.Global.UI.Quests;
using UI;
using UnityEngine;
using UnityEngine.UI;
using Utils.TweenAnimation;
using Utils.UiState;

namespace Game.Battle.Ui
{
	public abstract class BattleUiView : MonoBehaviour, IBattleUiView
	{
		[field: Header("BattleUiView")]
		[field: SerializeField]
		public GameObject[] DisabledHudsForIntro { get; set; }

		[field: SerializeField]
		public Image CinematicFade { get; private set; }

		[field: SerializeField]
		public VignetteView Vignette { get; private set; }

		[field: SerializeField]
		public VignetteBloodView BloodVignette { get; private set; }

		[field: SerializeField]
		public IncomingDamageNotificationsView IncomingDamageNotificationsView { get; private set; }

		[field: SerializeField]
		public StateElementBase PlayerRoleState { get; private set; }

		[field: SerializeField]
		public StateElementBase CharacterStateGroup { get; private set; }

		[field: SerializeField]
		public ItemQuickSlotPocketView[] QuickSlotsViews { get; private set; }

		[field: SerializeField]
		public ItemQuickSlotWeaponView WeaponFirstView { get; private set; }

		[field: SerializeField]
		public ItemQuickSlotWeaponView WeaponSecondView { get; private set; }

		[field: SerializeField]
		public RectTransform NicknameContainer { get; private set; }

		[field: SerializeField]
		public TweenAnimation NicknameContainerCanvasAnimation { get; private set; }

		[field: SerializeField]
		public RectTransform MarkersParent { get; private set; }

		[field: SerializeField]
		public RectTransform MarkersHintParent { get; private set; }

		[field: SerializeField]
		public RectTransform DamagePopupParent { get; private set; }

		[field: SerializeField]
		public TipPanelView TipPanelView { get; private set; }

		[field: SerializeField]
		public MinimapView MinimapView { get; private set; }

		[field: SerializeField]
		public PerformanceInfoView PerformanceInfoView { get; private set; }

		[field: SerializeField]
		public NetworkIssuesView NetworkIssuesView { get; private set; }

		[field: SerializeField]
		public GameObject VoiceIssuesView { get; private set; }

		[field: SerializeField]
		public Image BlockedShotMarker { get; private set; }

		[field: SerializeField]
		public InventoryCapacityView InventoryCapacityView { get; private set; }

		[field: SerializeField]
		public SurrenderView SurrenderView { get; private set; }

		[field: SerializeField]
		public SurrenderHighlightAnimationView SurrenderHighlightAnimationView { get; private set; }

		[field: SerializeField]
		public SurrenderOrderView SurrenderOrderView { get; private set; }

		[field: SerializeField]
		public ForceLeavePanelView ForceLeavePanelView { get; private set; }

		[field: Header("Quests")]
		[field: SerializeField]
		public QuestTutorialView QuestTutorialView { get; private set; }

		[field: SerializeField]
		public QuestEventView QuestEventView { get; private set; }

		[field: SerializeField]
		public CloseRoomView CloseRoomView { get; private set; }

		[field: SerializeField]
		public LocationNameView LocationName { get; private set; }

		[field: SerializeField]
		public LocationNameView LocationNameIntro { get; private set; }

		[field: SerializeField]
		public GameObject SkipIntroHint { get; private set; }

		[field: SerializeField]
		public TweenAnimation SkipIntroHideAnimation { get; private set; }

		[field: SerializeField]
		public LocationBorderExitSnackbarView LocationBorderExitSnackbarView { get; private set; }

		[field: SerializeField]
		public DeferredAlarmView DeferredAlarmView { get; private set; }

		[field: SerializeField]
		public HelicopterHeightView HelicopterHeightView { get; private set; }

		[field: SerializeField]
		public StateElementBase HelicopterInputHintState { get; private set; }

		[field: SerializeField]
		public HudActiveView HudActiveView { get; private set; }

		[field: SerializeField]
		public StateElementBase RadioState { get; private set; }

		[field: SerializeField]
		public StateElementBase EmotionState { get; private set; }

		[field: SerializeField]
		public GameObject MailContainer { get; private set; }

		[field: SerializeField]
		public GameObject VendorTreeHintContainer { get; private set; }

		[field: SerializeField]
		public NewContentIndicatorView VendorTreeHintIndicatorView { get; private set; }

		[field: SerializeField]
		public CompassView Compass { get; private set; }

		[field: SerializeField]
		public ClanBattleQuestPanelView ClanBattleQuestPanelView { get; private set; }

		[field: SerializeField]
		public ClanBattleTeamsProgressView ClanBattleTeamsProgressView { get; private set; }

		[field: SerializeField]
		public ClanShowdownIconUiView ClanShowdownIconUiView { get; private set; }

		[field: SerializeField]
		public IconNotificationView TaxPointIconUiView { get; private set; }

		[field: SerializeField]
		public ClanBattleFlagHudView ClanBattleFlagHudView { get; private set; }

		[field: SerializeField]
		public CargoUiView CargoUiView { get; private set; }

		[field: SerializeField]
		public ChatHudView ChatHudView { get; private set; }

		[field: SerializeField]
		public TermImprisonmentView TermImprisonmentView { get; private set; }

		[field: SerializeField]
		public NetStatsView NetStatsView { get; private set; }

		[field: SerializeField]
		public NetGraphView NetGraphView { get; private set; }

		[field: SerializeField]
		public KillLogsView KillLogsView { get; private set; }

		[field: SerializeField]
		public RadioNotificationView RadioNotificationView { get; private set; }

		[field: SerializeField]
		public StaminaBarView StaminaBarView { get; private set; }

		[field: SerializeField]
		public AmmoBarView AmmoBarView { get; private set; }

		[field: SerializeField]
		public GameObject PlotAlarmView { get; private set; }

		[field: SerializeField]
		public HoldingCellTimerView HoldingCellTimerView { get; private set; }

		[field: SerializeField]
		public Transform PlayerStaticBuffsParent { get; private set; }

		[field: SerializeField]
		public Transform PlayerDynamicBuffsParent { get; private set; }

		[field: SerializeField]
		public VoiceChatBattleDebugView VoiceChatBattleDebugView { get; private set; }
	}
}
