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
using Game.Global.UI;
using Game.Global.UI.Quests;
using UI;
using UnityEngine;
using UnityEngine.UI;
using Utils.TweenAnimation;
using Utils.UiState;

namespace Game.Battle.Ui
{
	public interface IBattleUiView
	{
		GameObject[] DisabledHudsForIntro { get; set; }

		Image CinematicFade { get; }

		RectTransform DamagePopupParent { get; }

		RectTransform MarkersParent { get; }

		RectTransform MarkersHintParent { get; }

		StateElementBase PlayerRoleState { get; }

		StateElementBase CharacterStateGroup { get; }

		VignetteView Vignette { get; }

		VignetteBloodView BloodVignette { get; }

		IncomingDamageNotificationsView IncomingDamageNotificationsView { get; }

		ItemQuickSlotPocketView[] QuickSlotsViews { get; }

		ItemQuickSlotWeaponView WeaponFirstView { get; }

		ItemQuickSlotWeaponView WeaponSecondView { get; }

		RectTransform NicknameContainer { get; }

		TweenAnimation NicknameContainerCanvasAnimation { get; }

		TipPanelView TipPanelView { get; }

		MinimapView MinimapView { get; }

		PerformanceInfoView PerformanceInfoView { get; }

		NetworkIssuesView NetworkIssuesView { get; }

		GameObject VoiceIssuesView { get; }

		Image BlockedShotMarker { get; }

		InventoryCapacityView InventoryCapacityView { get; }

		SurrenderView SurrenderView { get; }

		SurrenderHighlightAnimationView SurrenderHighlightAnimationView { get; }

		SurrenderOrderView SurrenderOrderView { get; }

		ForceLeavePanelView ForceLeavePanelView { get; }

		QuestTutorialView QuestTutorialView { get; }

		QuestEventView QuestEventView { get; }

		CloseRoomView CloseRoomView { get; }

		LocationNameView LocationName { get; }

		LocationNameView LocationNameIntro { get; }

		GameObject SkipIntroHint { get; }

		TweenAnimation SkipIntroHideAnimation { get; }

		LocationBorderExitSnackbarView LocationBorderExitSnackbarView { get; }

		DeferredAlarmView DeferredAlarmView { get; }

		HelicopterHeightView HelicopterHeightView { get; }

		StateElementBase HelicopterInputHintState { get; }

		HudActiveView HudActiveView { get; }

		StateElementBase RadioState { get; }

		StateElementBase EmotionState { get; }

		GameObject MailContainer { get; }

		GameObject VendorTreeHintContainer { get; }

		NewContentIndicatorView VendorTreeHintIndicatorView { get; }

		CompassView Compass { get; }

		ClanBattleQuestPanelView ClanBattleQuestPanelView { get; }

		ClanBattleTeamsProgressView ClanBattleTeamsProgressView { get; }

		ClanShowdownIconUiView ClanShowdownIconUiView { get; }

		IconNotificationView TaxPointIconUiView { get; }

		ClanBattleFlagHudView ClanBattleFlagHudView { get; }

		CargoUiView CargoUiView { get; }

		ChatHudView ChatHudView { get; }

		NetStatsView NetStatsView { get; }

		NetGraphView NetGraphView { get; }

		KillLogsView KillLogsView { get; }

		RadioNotificationView RadioNotificationView { get; }

		StaminaBarView StaminaBarView { get; }

		AmmoBarView AmmoBarView { get; }

		GameObject PlotAlarmView { get; }

		HoldingCellTimerView HoldingCellTimerView { get; }

		Transform PlayerStaticBuffsParent { get; }

		Transform PlayerDynamicBuffsParent { get; }

		VoiceChatBattleDebugView VoiceChatBattleDebugView { get; }
	}
}
