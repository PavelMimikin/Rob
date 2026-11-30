using Core.Updater;
using Game.Global.Clan.Model;

namespace Game.Global.Clan.ClanDialog
{
	public class ClanDialogAvailableByRanksUpdater : IUpdater
	{
		private readonly ClanModel _clanModel;

		private readonly ClanDialogView _dialogView;

		private readonly TabData<ClanTabs> _clanTabs;

		public ClanDialogAvailableByRanksUpdater(ClanModel clanModel, ClanDialogView dialogView, TabData<ClanTabs> clanTabs)
		{
		}

		public void Update()
		{
		}
	}
}
