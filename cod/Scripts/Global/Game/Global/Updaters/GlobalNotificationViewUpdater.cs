using Core.Updater;
using Framework.Core.Now;
using Game.Common;
using Game.Global.Cinematic;
using Game.Global.Clan;
using Game.Global.Clan.Model;
using Game.Global.Codex.Models;
using Game.Global.Localization;
using Game.Global.PlotAlarm.View;
using Game.Global.UI;
using Game.Shared.Models;
using Models.Models.RegionUserRealm;
using UI;

namespace Game.Global.Updaters
{
	public class GlobalNotificationViewUpdater : IUpdater
	{
		private readonly GlobalNotificationModel _globalNotificationModel;

		private readonly GlobalUISoundModel _uiSoundModel;

		private readonly GlobalNotificationView _notificationView;

		private readonly ClanShowdownNotificationView _showdownNotificationView;

		private readonly AppointmentNotificationView _appointmentResultGlobalNotification;

		private readonly TaxPointGlobalNotificationView _taxPointGlobalNotification;

		private readonly GlobalScreenContent _globalScreenContent;

		private readonly TaxPointGlobalNotificationView _conquestTaxPointGlobalNotification;

		private readonly ConfiscationNotificationView _confiscationNotificationView;

		private readonly PlotAlarmNotificationView _plotAlarmNotificationView;

		private readonly WinnerNumberNotificationView _winnerNumberNotificationView;

		private readonly WinnersNotificationView _winnersNotificationView;

		private readonly EvictedAlarmNotificationView _evictedAlarmNotificationView;

		private readonly ClientCodexModel _clientCodexModel;

		private readonly RealmBattleStateModel _realmBattleStateModel;

		private readonly ClanModel _clanModel;

		private readonly GlobalLocalizationKeys _localization;

		private readonly INow _now;

		private readonly RegionUserRealmModel _realmModel;

		private readonly IntroCinematicModel _introCinematicModel;

		private readonly Text<string, string> _newRealmCreatedNotification;

		public GlobalNotificationViewUpdater(GlobalModel globalModel, GlobalNotificationView notificationView, ClanShowdownNotificationView showdownNotificationView, AppointmentNotificationView appointmentResultGlobalNotification, TaxPointGlobalNotificationView taxPointGlobalNotification, TaxPointGlobalNotificationView conquestTaxPointGlobalNotification, ConfiscationNotificationView confiscationNotificationView, PlotAlarmNotificationView plotAlarmNotificationView, WinnerNumberNotificationView winnerNumberNotificationView, WinnersNotificationView winnersNotificationView, EvictedAlarmNotificationView evictedAlarmNotificationView, GlobalScreenContent globalScreenContent)
		{
		}

		public void Update()
		{
		}
	}
}
