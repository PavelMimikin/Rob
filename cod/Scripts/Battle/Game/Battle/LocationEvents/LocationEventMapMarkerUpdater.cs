using System.Collections.Generic;
using System.Numerics;
using Core;
using Core.Updater;
using Framework.Core.Now;
using Game.Battle.Map;
using Game.Battle.Markers;
using UnityEngine;

namespace Game.Battle.LocationEvents
{
	public class LocationEventMapMarkerUpdater : IUpdater
	{
		private readonly LocationEventsViewDescription _locationEventsViewDescription;

		private readonly INow _time;

		private readonly LocationEventModel _locationEventModel;

		private readonly MapMarkersModel _mapMarkersModel;

		private readonly MarkersModel _markersModel;

		private readonly List<LocationEventMapMarkerModel> _mapMarkerModels;

		private readonly List<LocationEventMarkerModel> _markerModels;

		private IRegisterDisposable _disposable;

		private bool _isShowings;

		private bool _isPreparing;

		public LocationEventMapMarkerUpdater(BattleModel battleModel, LocationEventsViewDescription locationEventsViewDescription, INow time, IRegisterDisposable disposable)
		{
		}

		public void Update()
		{
		}

		private void RecreateMarkers()
		{
		}

		private Marker GetMarkerType()
		{
			return Marker.Exit;
		}

		private Vector3 GetMarkerPosition(Vector3 vector3)
		{
			//IL_0002: Unknown result type (might be due to invalid IL or missing references)
			//IL_0008: Unknown result type (might be due to invalid IL or missing references)
			return default(Vector3);
		}
	}
}
