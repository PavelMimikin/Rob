using Core;
using Core.Updater;
using Framework.Core.Now;
using Game.Battle.Markers.Markers3D;
using Game.Battle.Markers.Markers3D.Models;
using UnityEngine;

namespace Game.Battle.Markers
{
	public class LootContainerMarkersUpdater : IUpdater
	{
		private readonly IBattleEntitiesModel _battleEntitiesModel;

		private readonly MarkerViewDescriptions _markerDescriptions;

		private readonly INow _now;

		private readonly MarkersModel _markersModel;

		private readonly Markers3DModel _markers3DModel;

		private readonly Marker3DTimerModel _marker3DModel;

		private readonly DefaultMarkerModel _markerModel;

		private readonly Transform _viewTransform;

		private readonly long _startTs;

		private readonly float _markersSwitchDistanceSqr;

		private bool? _isShowMarker3D;

		public LootContainerMarkersUpdater(BattleModel battleModel, Transform viewTransform, float markersSwitchDistanceSqr, long startTs, MarkerViewDescriptions markerDescriptions, DefaultMarkerModel markerModel, Marker3DTimerModel marker3DModel, IRegisterDisposable registerDisposable)
		{
		}

		public void Update()
		{
		}

		private void ShowMarker()
		{
		}

		private void ShowMarker3D()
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
