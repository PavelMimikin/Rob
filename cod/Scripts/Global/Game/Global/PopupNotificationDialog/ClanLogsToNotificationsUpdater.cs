using Core.Updater;
using Framework.Core.Now;
using Game.Common;
using Game.Global.Chat;
using Game.Global.Clan.Model;
using Game.Global.PlotAlarm.Model;
using Game.Shared.Models;
using Models.Models.PublicId;

namespace Game.Global.PopupNotificationDialog
{
	public class ClanLogsToNotificationsUpdater : IUpdater
	{
		private readonly ClanModel _clanModel;

		private readonly GlobalNotificationModel _globalNotificationModel;

		private readonly PlotAlarmNotificationModel _plotAlarmNotificationModel;

		private readonly PublicIdModel _publicIdModel;

		private readonly GlobalScreenContent _globalScreenContent;

		private readonly SystemChatMessageSource _clanBattleChat;

		private readonly INow _now;

		private byte[] _lastLogData;

		private long _lastNotificationTs;

		private bool _hasClan;

		public ClanLogsToNotificationsUpdater(GlobalModel globalModel, GlobalScreenContent globalScreenContent, INow now)
		{
		}

		public void Update()
		{
		}

		private void SetLastNotification()
		{
		}
	}
}
