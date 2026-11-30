using Content;
using Core;
using Core.Updater;
using Game.Common;
using Game.Global;
using Game.Realm.Sectors;
using UnityEngine;

namespace Game.Realm.Map.HomeMarker
{
	public class RealmSectorMarkersUpdater : IUpdater
	{
		private readonly IUpdater _updater;

		public RealmSectorMarkersUpdater(GlobalModel globalModel, RealmModel realmModel, RealmGridView realmGridView, GlobalScreenContent globalScreenContent, IComponentInstantiateContent<RealmSectorMarkerView> sectorMarkerContent, Transform markersParent, IRegisterDisposable registerDisposable)
		{
		}

		public void Update()
		{
		}
	}
}
