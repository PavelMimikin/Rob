using Core.Updater;
using Models.Models.Realm;
using Models.References.Realm;

namespace Game.Realm.Sectors
{
	public class RealmSectorSettlementsUpdater : IUpdater
	{
		private readonly SectorDescription _sectorDescription;

		private readonly RealmCellsView _sectorView;

		private readonly RealmVersion _realmVersion;

		private bool _isUpdated;

		public RealmSectorSettlementsUpdater(SectorDescription sectorDescription, RealmCellsView sectorView, RealmVersion realmVersion)
		{
		}

		public void Update()
		{
		}
	}
}
