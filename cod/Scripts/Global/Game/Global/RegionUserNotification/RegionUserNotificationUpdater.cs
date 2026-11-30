using Core.Updater;
using Framework.Core.Now;
using Game.Common;
using Game.Global.PlayerPrefsFile;
using Game.Global.PlotAlarm.Model;
using Game.Shared.Models;
using Models.Models.PublicId;

namespace Game.Global.RegionUserNotification
{
	public class RegionUserNotificationUpdater : IUpdater
	{
		private readonly RegionUserNotificationModel _regionUserNotificationModel;

		private readonly PersonalNotificationModel _personalNotificationModel;

		private readonly GlobalNotificationModel _globalNotificationModel;

		private readonly PlotAlarmNotificationModel _plotAlarmNotificationModel;

		private readonly PublicIdModel _publicIdModel;

		private readonly INow _now;

		private readonly RegionUserNotificationsLocalization _regionUserNotificationsLocalization;

		private readonly GlobalScreenContent _globalScreenContent;

		private readonly UnlockedSkinsPrefsModel _unlockedSkinsPrefsModel;

		public RegionUserNotificationUpdater(GlobalModel globalModel, INow now, RegionUserNotificationsLocalization regionUserNotificationsLocalization, GlobalScreenContent globalScreenContent)
		{
		}

		public void Update()
		{
		}
	}
}
