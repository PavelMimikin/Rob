using System;
using System.Collections.Generic;
using Core;
using Core.Updater;
using Framework.Core.Now;
using UnityEngine;

namespace Game.Battle.Markers
{
	public class FirstLookMarkerUpdater : IUpdater
	{
		protected readonly MarkerViewDescriptions _markerViewDescriptions;

		private readonly Vector3 _position;

		private readonly HashSet<Collider> _targetColliders;

		private readonly Marker _markerType;

		protected readonly INow _now;

		private readonly MarkersModel _markers;

		private readonly Func<bool> _shouldRemoveMarker;

		private readonly bool _glowAnimation;

		private IFirstLookMarkerModel _markerModel;

		private bool _isVisible;

		public FirstLookMarkerUpdater(BattleModel battleModel, MarkerViewDescriptions markerViewDescriptions, Vector3 position, HashSet<Collider> targetColliders, Marker markerType, IRegisterDisposable registerDisposable, Func<bool> shouldRemoveMarker = null, bool glowAnimation = false)
		{
		}

		protected virtual IFirstLookMarkerModel CreateMarkerModel(Vector3 position, HashSet<Collider> targetColliders, Marker markerType)
		{
			return null;
		}

		public void Update()
		{
		}

		private void AddMarker()
		{
		}

		private void RemoveMarker()
		{
		}
	}
}
