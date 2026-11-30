using Core.Updater;
using Game.Global.Clan.Model;
using Models.Models.Coins;

namespace Game.Global.Clan
{
	public class ClanFinancesUpdater : IUpdater
	{
		private readonly ClanModel _clanModel;

		private readonly ClanFinancesView _view;

		public ClanFinancesUpdater(ClanModel clanModel, CoinsAccessModel coinsAccessModel, ClanFinancesView view)
		{
		}

		public void Update()
		{
		}
	}
}
