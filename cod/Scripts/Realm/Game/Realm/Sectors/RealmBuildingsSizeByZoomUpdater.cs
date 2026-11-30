using System.Collections.Generic;
using Core.Updater;
using Game.Realm.Detail;
using Game.Realm.SettlementBuilding;

namespace Game.Realm.Sectors
{
	public class RealmBuildingsSizeByZoomUpdater : IUpdater
	{
		private readonly List<RealmBuildingsMarkerView> _buildings;

		private readonly RealmDetailModel _detailModel;

		private bool _isDetailDistance;

		public RealmBuildingsSizeByZoomUpdater(RealmDetailModel detailModel, List<RealmBuildingsMarkerView> buildings)
		{
		}

		public void Update()
		{
		}
	}
}
