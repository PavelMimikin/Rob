using Core.Updater;
using Framework.Core.Now;
using Game.Global.Clan.Model;
using Game.Realm.ConquestSector.Model;
using Models.Models.Realm;

namespace Game.Realm.ConquestSector.Updater
{
	public class ConquestSectorDialogModelUpdater : IUpdater
	{
		private readonly ConquestSectorDialogModel _model;

		private readonly ClanModel _clanModel;

		private readonly INow _now;

		private readonly RealmVersion _realmVersion;

		private readonly ClanBattleBetModel _betModel;

		public ConquestSectorDialogModelUpdater(ConquestSectorDialogModel model, ClanModel clanModel, INow now, RealmVersion realmVersion)
		{
		}

		public void Update()
		{
		}

		private bool GetAvailableByNeighbours()
		{
			return false;
		}

		private bool HasAnyBet()
		{
			return false;
		}
	}
}
