using Core.Updater;
using Game.Global.Clan.Model;
using Game.Shared.Models;

namespace Game.Global.Clan.Updater
{
	public class ClanRemovingBetErrorUpdater : IUpdater
	{
		private readonly ClanModel _clanModel;

		private readonly GlobalUISoundModel _soundModel;

		private readonly PersonalNotificationModel _personalNotificationModel;

		public ClanRemovingBetErrorUpdater(GlobalModel globalModel)
		{
		}

		public void Update()
		{
		}
	}
}
