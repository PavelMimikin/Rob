using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using Core;
using Core.Updater;
using Game.Battle.Entities.SecurityAlarm.Models;
using Game.Battle.Map;
using Game.Battle.Markers;
using Game.Battle.Ui.HUD.Compass;
using Game.Locations.BuildingDifficulty;
using UnityEngine;

namespace Game.Battle.Entities.SecurityAlarm
{
	public class BattleAlarmMarkersModelUpdater : IUpdater
	{
		private readonly long _fadeDelay;

		private readonly BattleAlarmMarkersModel _alarmsModel;

		private readonly MarkersModel _markersModel;

		private readonly MapMarkersModel _mapMarkersModel;

		private readonly CompassMarkersModel _compassMarkersModel;

		private readonly MapBuildingsModel _mapBuildingsModel;

		[TupleElementNames(new string[] { "markerModel", "mapMarkerModel", "compassMarkerModel" })]
		private readonly Dictionary<Vector3, ValueTuple<TimerAlphaMarkerModel, TimerAlphaMapMarkerModel, CompassAlarmMarkerModel>> _activeAlarms;

		public BattleAlarmMarkersModelUpdater(BattleModel battleModel, long fadeDelay, IRegisterDisposable disposable)
		{
		}

		public void Update()
		{
		}

		private void RefreshActiveAlarm(Vector3 positionToRefresh)
		{
		}

		private void RemoveMarker(Vector3 positionToRefresh)
		{
		}

		private void AddOrUpdateMarker(Vector3 position, long startTs, long duration)
		{
		}
	}
}
