using Core.Updater;
using Framework.Core.Now;
using Game.Global.Clan.Model;
using Game.Shared.Models;
using Models.Models.RegionUserBattleRoom;

namespace Game.Global.PopupNotificationDialog
{
	public class ClanAppointmentNotificationUpdater : IUpdater
	{
		private const long _timeGapToShowNotification = 3000L;

		private readonly ClanModel _clanModel;

		private readonly GlobalNotificationModel _globalNotificationModel;

		private readonly ClanBattleAppointmentNotificationsModel _clanBattleAppointmentNotificationsModel;

		private readonly INow _now;

		private readonly RegionUserBattleRoomModel _battleRoomModel;

		public ClanAppointmentNotificationUpdater(GlobalModel globalModel, INow now)
		{
		}

		public void Update()
		{
		}
	}
}
