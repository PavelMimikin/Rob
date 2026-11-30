using System;
using System.Collections.Generic;
using Core;
using Core.Updater;
using UnityEngine;

namespace Game.Battle.Markers
{
	public class TriggerFirstLookMarkerUpdater : IUpdater
	{
		private readonly TriggerFirstLookMarkerModel _model;

		private readonly BattleModel _battleModel;

		private readonly MarkerViewDescriptions _markerViewDescriptions;

		private readonly Vector3 _position;

		private readonly HashSet<Collider> _targetColliders;

		private readonly Marker _markerType;

		private readonly Func<bool> _shouldRemoveMarker;

		private RegisterDisposable _registerDisposable;

		private FirstLookMarkerUpdater _updater;

		public TriggerFirstLookMarkerUpdater(TriggerFirstLookMarkerModel model, BattleModel battleModel, MarkerViewDescriptions markerViewDescriptions, Vector3 position, HashSet<Collider> targetColliders, Marker markerType, IRegisterDisposable registerDisposable, Func<bool> shouldRemoveMarker = null)
		{
		}

		public void Update()
		{
		}
	}
}
