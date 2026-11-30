using Core.Updater;
using Framework.Core.Now;
using Game.Common;
using Game.Global.Chat;
using Game.Global.Clan;
using Game.Global.Clan.Model;
using Game.Global.PlotAlarm.Model;
using Game.Global.Sectors;
using Game.Shared.Models;

namespace Game.Global.PlotAlarm
{
	public class PlotAlarmToGlobalNotificationUpdater : IUpdater
	{
		private readonly INow _now;

		private readonly ChatLocalization _chatLocalization;

		private readonly GlobalNotificationModel _globalNotificationModel;

		private readonly PlotAlarmNotificationModel _plotAlarmNotificationModel;

		private readonly SystemChatMessageSource _chat;

		private readonly ClanRankViewDescriptions _clanRankViewDescriptions;

		private readonly SectorsViewDescription _conquestSectorViewDescriptions;

		private readonly ClanModel _clanModel;

		public PlotAlarmToGlobalNotificationUpdater(GlobalModel globalModel, INow now, GlobalScreenContent globalScreenContent)
		{
		}

		public void Update()
		{
		}
	}
}
