using Core.Updater;
using Game.Global;
using Game.Realm.Detail;
using Models.References.Realm;

namespace Game.Realm.Sectors
{
	public class RealmSectorRoadViewUpdater : IUpdater
	{
		private readonly RealmInfoModel _realmInfoModel;

		private readonly RealmDetailModel _realmDetailModel;

		private readonly RealmSectorRoadView _view;

		private readonly SectorDescription _fromSectorDescription;

		private readonly SectorDescription _toSectorDescription;

		public RealmSectorRoadViewUpdater(RealmInfoModel realmInfoModel, RealmDetailModel realmDetailModel, RealmSectorRoadView view)
		{
		}

		public void Update()
		{
		}
	}
}
