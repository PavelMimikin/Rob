using Core;
using Core.Updater;
using Framework.Core.Now;
using Game.Battle.EntityModel.FurnitureLoot;
using Game.Battle.Markers;
using Game.Battle.Markers.Markers3D;
using Game.Battle.Markers.Markers3D.Models;
using Models.Models.PublicId;
using UnityEngine;

namespace Game.Battle.Entities.FurnitureLoot
{
	public class FurnitureLootMarkersUpdater : IUpdater
	{
		private readonly FurnitureLootView _view;

		private readonly MarkerViewDescriptions _markerDescriptions;

		private readonly INow _now;

		private readonly MarkersModel _markersHud;

		private readonly FirstLookMarkerModel _markerHudModel;

		private readonly Markers3DModel _markers3DModel;

		private readonly Marker3DTimerModel _marker3DModel;

		private readonly bool _isOwner;

		private Vector3 _viewPosition;

		private bool _canSeeMarker3D;

		public FurnitureLootMarkersUpdater(PublicIdModel globalModelPublicIdModel, BattleModel battleModel, FurnitureLootEntityModel model, FurnitureLootView view, FurnitureLootViewDescription viewDescription, MarkerViewDescriptions markerDescriptions, BattleScreenContent battleScreenContent, IRegisterDisposable registerDisposable)
		{
		}

		public void Update()
		{
		}

		private long GetMinimalShowEndTs(Marker marker)
		{
			return 0L;
		}

		private void RemoveMarkers()
		{
		}

		private void TryAddMarker(Marker3DModel marker3DModel)
		{
		}

		private void TryRemoveMarker(Marker3DModel marker3DModel)
		{
		}
	}
}
