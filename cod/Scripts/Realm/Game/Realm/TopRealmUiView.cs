using Game.Global.Clan;
using Game.Global.PlotAlarm.View;
using Game.Global.UI;
using Game.Realm.Notifications.Views;
using Game.Realm.UI;
using UI;
using UnityEngine;

namespace Game.Realm
{
	public class TopRealmUiView : MonoBehaviour
	{
		[field: SerializeField]
		public GlobalInputHoldView HoldView { get; private set; }

		[field: SerializeField]
		public GlobalNotificationView GlobalNotificationView { get; private set; }

		[field: SerializeField]
		public ConfiscationNotificationView ConfiscationNotificationView { get; private set; }

		[field: SerializeField]
		public ClanShowdownNotificationView ClanShowdownNotificationView { get; private set; }

		[field: SerializeField]
		public AppointmentNotificationView AppointmentResultGlobalNotification { get; private set; }

		[field: SerializeField]
		public TaxPointGlobalNotificationView TaxPointGlobalNotificationView { get; private set; }

		[field: SerializeField]
		public TaxPointGlobalNotificationView ConquestTaxPointGlobalNotificationView { get; private set; }

		[field: SerializeField]
		public TopRealmHudActiveView HudActiveView { get; private set; }

		[field: SerializeField]
		public RealmSectorConquestNotificationView RealmSectorNotificationView { get; private set; }

		[field: SerializeField]
		public NewSettlementsUnlockedNotificationView NewSettlementsNotificationView { get; private set; }

		[field: SerializeField]
		public PlotAlarmNotificationView PlotAlarmNotificationView { get; private set; }

		[field: SerializeField]
		public EvictedAlarmNotificationView EvictedAlarmNotificationView { get; private set; }

		[field: SerializeField]
		public WinnerNumberNotificationView WinnerNumberNotificationView { get; private set; }

		[field: SerializeField]
		public WinnersNotificationView WinnersNotificationView { get; private set; }
	}
}
