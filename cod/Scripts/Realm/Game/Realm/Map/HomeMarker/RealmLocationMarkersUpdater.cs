using Content.ContentWrappers;
using Core;
using Core.Updater;
using Game.Global;
using Game.Realm.Sectors;
using Game.Shared.Models;
using Game.UI;
using Models.References.Location;
using UnityEngine;

namespace Game.Realm.Map.HomeMarker
{
	public class RealmLocationMarkersUpdater : IUpdater
	{
		private readonly RealmModel _realmModel;

		private readonly ClickableItemsModel<LocationDescription> _markerItems;

		private readonly RealmMapMarkersModel _markersModel;

		private readonly LoadingModel _loadingModel;

		private bool _isShowed;

		public RealmLocationMarkersUpdater(GlobalModel globalModel, RealmModel realmModel, RealmGridView realmGridView, PooledLoadedComponentContent<RealmLocationMarkerView> iconMarkerInstantiate, Transform parentUI, LocationNameViewDescriptions locationDescription, ClickableItemsModel<LocationDescription> markerItems, IRegisterDisposable registerDisposable)
		{
		}

		public void Update()
		{
		}

		private void UpdateView()
		{
		}

		private void CreateIconMarker(PooledLoadedComponentContent<RealmLocationMarkerView> iconMarkerInstantiate, Transform parentUI, LocationNameViewDescriptions locationDescription, LocationDescription description, RealmLocationView location)
		{
		}

		private void Dispose()
		{
		}
	}
}
