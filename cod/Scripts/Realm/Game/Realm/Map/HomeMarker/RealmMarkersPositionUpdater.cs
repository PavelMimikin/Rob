using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using Core.Updater;
using Game.Realm.Sectors;
using UnityEngine;

namespace Game.Realm.Map.HomeMarker
{
	public class RealmMarkersPositionUpdater : IUpdater
	{
		private const int _iterations = 4;

		private const float _arrowBaseAngle = -90f;

		private const float _homeMarkerBaseAngle = 0f;

		private const float _homeMarkerSnapAngle = 45f;

		private const float _markerSize = 55f;

		private readonly RealmModel _realmModel;

		private readonly RealmGridView _realmGridView;

		private readonly RectTransform _screenParent;

		private readonly RectTransform _markersContainer;

		private readonly bool _needUseInfoPanelAsBorder;

		private readonly Camera _camera;

		private readonly List<RealmMapMarker> _activeMarkers;

		private readonly Dictionary<RealmMapMarker, Vector2> _screenPositions;

		[TupleElementNames(new string[] { "isInsideRectangle", "isInsideEllipse" })]
		private readonly Dictionary<RealmMapMarker, ValueTuple<bool, bool>> _targetZoneStates;

		private readonly Vector2 _leftDownBorder;

		private Vector2 _rightUpBorder;

		private bool _isInfoPanelOpened;

		public RealmMarkersPositionUpdater(RealmModel realmModel, RealmScreenView realmScreenView, RealmGridView realmGridView, RectTransform screenParent, RectTransform markersContainer, bool needUseInfoPanelAsBorder)
		{
		}

		public void Update()
		{
		}

		private void ClearMarkers()
		{
		}

		private void InitializeMarker(RealmMapMarker marker)
		{
		}

		private void UpdateMarkerView(RealmMapMarker marker)
		{
		}

		private void ResolveCollisions()
		{
		}

		private Vector2 WorldToScreenPosition(Vector3 worldPosition)
		{
			//IL_0002: Unknown result type (might be due to invalid IL or missing references)
			//IL_0008: Unknown result type (might be due to invalid IL or missing references)
			return default(Vector2);
		}

		private Vector2 ParentNormalizedToScreenPosition(Vector2 parentNormalizedPosition)
		{
			//IL_0002: Unknown result type (might be due to invalid IL or missing references)
			//IL_0008: Unknown result type (might be due to invalid IL or missing references)
			return default(Vector2);
		}

		private Vector2 ScreenToParentNormalizedPosition(Vector2 screenPosition)
		{
			//IL_0002: Unknown result type (might be due to invalid IL or missing references)
			//IL_0008: Unknown result type (might be due to invalid IL or missing references)
			return default(Vector2);
		}
	}
}
