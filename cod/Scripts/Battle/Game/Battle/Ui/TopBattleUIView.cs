using Game.Battle.ClanBattle;
using Game.Battle.Ui.HUD;
using Game.Global.Clan;
using Game.Global.PlotAlarm.View;
using Game.Global.PopupNotificationDialog;
using Game.Global.UI;
using UI;
using UnityEngine;

namespace Game.Battle.Ui
{
	public class TopBattleUIView : MonoBehaviour, ITopBattleUIView
	{
		[field: SerializeField]
		public TopHudActivateView HudActivateView { get; private set; }

		[field: SerializeField]
		public GlobalNotificationView GlobalNotificationView { get; private set; }

		[field: SerializeField]
		public ConfiscationNotificationView ConfiscationNotificationView { get; private set; }

		[field: SerializeField]
		public ConfiscationFinalMessageView ConfiscationFinalMessageView { get; private set; }

		[field: SerializeField]
		public CountdownNotificationView ConfiscationCountdownView { get; private set; }

		[field: SerializeField]
		public ClanShowdownNotificationView ClanShowdownNotificationView { get; private set; }

		[field: SerializeField]
		public ClanBattleResultNotificationView ClanBattleResultNotificationView { get; private set; }

		[field: SerializeField]
		public CountdownNotificationView CountdownNotificationView { get; private set; }

		[field: SerializeField]
		public AppointmentNotificationView AppointmentResultGlobalNotification { get; private set; }

		[field: SerializeField]
		public TaxPointGlobalNotificationView TaxPointGlobalNotificationView { get; private set; }

		[field: SerializeField]
		public TaxPointGlobalNotificationView ConquestTaxPointGlobalNotificationView { get; private set; }

		[field: SerializeField]
		public LocationEventNotificationView LocationEventNotificationView { get; private set; }

		[field: SerializeField]
		public PlotAlarmNotificationView PlotAlarmNotificationView { get; private set; }

		[field: SerializeField]
		public EvictedAlarmNotificationView EvictedAlarmNotificationView { get; private set; }

		[field: SerializeField]
		public WinnerNumberNotificationView WinnerNumberNotificationView { get; private set; }

		[field: SerializeField]
		public WinnersNotificationView WinnersNotificationView { get; private set; }

		[field: SerializeField]
		public VignetteView Vignette { get; private set; }

		[field: SerializeField]
		public GlobalInputHoldView HoldView { get; private set; }

		public void Init()
		{
		}
	}
}
