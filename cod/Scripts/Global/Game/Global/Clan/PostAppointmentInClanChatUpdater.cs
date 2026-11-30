using Core.Updater;
using Framework.Core.Now;
using Game.Common;
using Game.Global.Chat;
using Game.Global.Clan.Model;
using Game.Global.Clan.ViewDescriptions;
using Game.Global.Sectors;

namespace Game.Global.Clan
{
	public class PostAppointmentInClanChatUpdater : IUpdater
	{
		private readonly ClanModel _clanModel;

		private readonly SystemChatMessageSource _clanChat;

		private readonly ChatLocalization _chatLocalization;

		private readonly ClanConquestObjectTypeViewDescriptions _conquestObjectsViewDescriptions;

		private readonly SectorsViewDescription _conquestSectorViewDescriptions;

		private readonly INow _now;

		public PostAppointmentInClanChatUpdater(ClanModel clanModel, GlobalScreenContent globalScreenContent, INow now)
		{
		}

		public void Update()
		{
		}
	}
}
