using Core.Updater;
using Models.Models.OwnedClanConquestItemsModel;
using Models.Models.Realm;
using Models.References.ClanBattle;
using Models.References.Realm;

namespace Game.Global.Clan.ClanDialog
{
	public class ClanBonusesUpdater : IUpdater
	{
		private readonly ClanInfoContainerView _view;

		private readonly IOwnedClanConquestItemsModel<ClanConquestObjectTypeDescription> _conquestObjects;

		private readonly IOwnedClanConquestItemsModel<SectorDescription> _conquestSectors;

		private readonly RealmVersion _realmVersion;

		public ClanBonusesUpdater(ClanInfoContainerView view, IOwnedClanConquestItemsModel<ClanConquestObjectTypeDescription> conquestObjects, IOwnedClanConquestItemsModel<SectorDescription> conquestSectors, RealmVersion realmVersion)
		{
		}

		public void Update()
		{
		}
	}
}
