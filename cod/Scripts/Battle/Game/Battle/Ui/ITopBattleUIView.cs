using Game.Battle.ClanBattle;
using Game.Battle.Ui.HUD;
using Game.Global.Clan;
using Game.Global.PlotAlarm.View;
using Game.Global.PopupNotificationDialog;
using Game.Global.UI;
using UI;

namespace Game.Battle.Ui
{
	public interface ITopBattleUIView
	{
		TopHudActivateView HudActivateView { get; }

		GlobalNotificationView GlobalNotificationView { get; }

		ConfiscationNotificationView ConfiscationNotificationView { get; }

		ConfiscationFinalMessageView ConfiscationFinalMessageView { get; }

		CountdownNotificationView ConfiscationCountdownView { get; }

		ClanShowdownNotificationView ClanShowdownNotificationView { get; }

		ClanBattleResultNotificationView ClanBattleResultNotificationView { get; }

		CountdownNotificationView CountdownNotificationView { get; }

		AppointmentNotificationView AppointmentResultGlobalNotification { get; }

		TaxPointGlobalNotificationView TaxPointGlobalNotificationView { get; }

		TaxPointGlobalNotificationView ConquestTaxPointGlobalNotificationView { get; }

		LocationEventNotificationView LocationEventNotificationView { get; }

		PlotAlarmNotificationView PlotAlarmNotificationView { get; }

		WinnerNumberNotificationView WinnerNumberNotificationView { get; }

		WinnersNotificationView WinnersNotificationView { get; }

		VignetteView Vignette { get; }

		GlobalInputHoldView HoldView { get; }

		EvictedAlarmNotificationView EvictedAlarmNotificationView { get; }

		void Init();
	}
}
