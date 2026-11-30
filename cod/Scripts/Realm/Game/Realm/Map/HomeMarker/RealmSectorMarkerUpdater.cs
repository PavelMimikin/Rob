using Core.Updater;
using Game.Common;
using Game.Global;
using Game.Global.Clan;
using Game.Realm.Detail;
using Game.Realm.Map.Ownership;
using Models.References.Realm;

namespace Game.Realm.Map.HomeMarker
{
	public class RealmSectorMarkerUpdater : IUpdater
	{
		private readonly SectorDescription _sectorDescription;

		private readonly RealmSectorMarkerView _view;

		private readonly RealmMapOwnershipChangesModel _realmMapOwnershipChangesModel;

		private readonly ClanEmblemViewDescriptions _clanEmblemViewDescriptions;

		private readonly RealmDetailModel _detailModel;

		private readonly IRealmInfoSourceModel _realmInfoSourceModel;

		private readonly RealmInfoModel _realmInfoModel;

		private bool _isDetailDistance;

		private bool _isInited;

		public RealmSectorMarkerUpdater(GlobalModel globalModel, RealmModel realmModel, SectorDescription sectorDescription, RealmSectorMarkerView view, bool isBurned, GlobalScreenContent globalScreenContent)
		{
		}

		public void Update()
		{
		}
	}
}
