using Core.Updater;
using Game.Global.Clan.Model;

namespace Game.Global.Clan.ClanDialog
{
	public class OpenClanDialogAfterCreatingUpdater : IUpdater
	{
		private readonly ClanDialogModel _dialogModel;

		private readonly ClanModel _clanModel;

		public OpenClanDialogAfterCreatingUpdater(ClanDialogModel dialogModel, ClanModel clanModel)
		{
		}

		public void Update()
		{
		}
	}
}
