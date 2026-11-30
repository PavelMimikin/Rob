using System;
using System.Collections.Generic;
using ColorTheme;
using Content.Disposable;
using Core;
using Core.Collections;
using Core.Updater;
using Framework.Core.Now;
using Game.Battle.Entities.Grenade;
using Game.Battle.Entities.Player.Camera;
using Game.Battle.Map;
using Game.Battle.Markers.Scream;
using Game.Battle.Markers.Sound;
using Game.Battle.Markers.Spectator;
using Game.Battle.UiUpdater;
using Game.Global.Party;
using Game.Global.UserColor;
using Inputs;
using UnityEngine;

namespace Game.Battle.Markers
{
	public class MarkersUpdater : IUpdater
	{
		private const float _aimingDistanceHide = 0.03f;

		private const float _minAlpha = 0f;

		private const float _maxAlpha = 1f;

		private const float _minViewport = 0f;

		private const float _maxViewport = 1f;

		private const float _minPingLineRotation = -45f;

		private const float _maxPingLineRotation = 45f;

		private const float _pingLineSizeToEndLerpRotation = 25f;

		private const float _pingLineSizeStartToLerpRotation = 50f;

		private const int _iterations = 3;

		private const float _pushFactor = 0.45f;

		private readonly HashSet<Marker> _alwaysShowAtLeastOneClosestMarkerGroup;

		private readonly HashSet<Marker> _visibleInAimMarkerGroup;

		private readonly MarkerViewDescriptions _markerViewDescriptions;

		private readonly MarkerFadeByTimerViewDescription _markerFadeByTimerViewDescription;

		private readonly GrenadeViewDescriptions _grenadeViewDescriptions;

		private readonly SoundMarkerViewDescriptions _soundMarkerViewDescriptions;

		private readonly BattleScreenContent _battleScreenContent;

		private readonly UserColorViewDescriptions _userColorViewDescriptions;

		private readonly MarkersModel _markersModel;

		private readonly BattleCameraModel _cameraModel;

		private readonly Camera _camera;

		private readonly RectTransform _rectCanvas;

		private readonly RectTransform _markerParent;

		private readonly IBattleEntitiesModel _battleEntitiesModel;

		private readonly MapMarkerViewDescriptions _mapMarkerViewDescriptions;

		private readonly INow _now;

		private readonly DeviceModel _deviceModel;

		private readonly HudSortedViewsModel _hudSortedViewsModel;

		private readonly List<IMarkerModel> _markerModels;

		private readonly BidirectionalDictionary<IMarkerModel, SortedView> _sortedViews;

		private readonly Dictionary<IMarkerModel, IDisposableContent<MarkerView>> _defaultMarkerViews;

		private readonly Dictionary<IMarkerModel, IDisposableContent<ProgressMarkerView>> _progressMarkerViews;

		private readonly Dictionary<IMarkerModel, IDisposableContent<CapturePointMarkerView>> _capturePointMarkerViews;

		private readonly Dictionary<IMarkerModel, IDisposableContent<PingMarkerView>> _pingMarkerViews;

		private readonly Dictionary<IMarkerModel, IDisposableContent<LocationEventMarkerView>> _locationEventMarkerViews;

		private readonly Dictionary<IMarkerModel, IDisposableContent<ScreamMarkerView>> _screamMarkerViews;

		private readonly Dictionary<IMarkerModel, IDisposableContent<SpectatorMarkerView>> _spectatorMarkerViews;

		private readonly Dictionary<IMarkerModel, IDisposableContent<GrenadeMarkerView>> _grenadeMarkerViews;

		private readonly Dictionary<IMarkerModel, IDisposableContent<SoundMarkerView>> _soundMarkerViews;

		private readonly Dictionary<Marker, int> _markerCounts;

		private readonly Dictionary<SoundMarkerRadiusDescription.Radius, int> _soundMarkerCounts;

		private readonly HashSet<IMarkerModel> _disabledMarkers;

		private readonly List<IMarkerModel> _removingMarkers;

		private readonly ColorPartyViewDescription _partyColor;

		private readonly RaycastHit[] _firstLookMarkerRaycasts;

		private readonly float _markerSizeYNormalized;

		private readonly float _markerSizeXSqrNormalized;

		private readonly float _markerSizeXNormalized;

		private readonly List<ValueTuple<MarkerView, Vector2, bool>> _markersToResolveCollision;

		private IMarkerModel _closestMarkerModelInCaseWhenNoMarkersAreVisible;

		public MarkersUpdater(BattleScreenContent battleScreenContent, UserColorViewDescriptions userColorViewDescriptions, MarkersModel markersModel, BattleCameraModel cameraModel, Camera camera, RectTransform rectCanvas, RectTransform markerParent, IBattleEntitiesModel battleEntitiesModel, MapMarkerViewDescriptions mapMarkerViewDescriptions, INow now, DeviceModel deviceModel, IRegisterDisposable registerDisposable, HudSortedViewsModel hudSortedViewsModel)
		{
		}

		public void Update()
		{
		}

		private void RemoveMarkers()
		{
		}

		private void DisposeMarker(IMarkerModel model)
		{
		}

		private void CreateMarkers()
		{
		}

		private PaletteColor GetColor(IMarkerModel model, MarkerViewDescription viewDescription)
		{
			return null;
		}

		private void UpdateMarkers()
		{
		}

		private void ResolveCollisions()
		{
		}

		private static double SqrDistance(Vector2 a, Vector2 b)
		{
			return 0.0;
		}

		private void LimitMarkers()
		{
		}

		private void UpdateGrenadeMarker(GrenadeMarkerModel model, GrenadeMarkerView view, GrenadeViewDescription viewDescription, bool insideEllipse)
		{
		}

		private void UpdateLine(bool inScreen, Vector3 markerDataPosition, PingMarkerView markerView, Vector2 position, float distance)
		{
		}

		private void UpdateFirstLookMarker(IFirstLookMarkerModel firstLookMarkerModel)
		{
		}

		private void UpdateSoundMarker(SoundMarkerModel model, SoundMarkerView view, float rotation)
		{
		}

		private Vector2 GetPosition(IMarkerModel model, MarkerViewDescription markerViewDescription, out Vector2 canvasNormalizedPosition, out float markerRotation, out bool isInVisibleZone)
		{
			//IL_0001: Unknown result type (might be due to invalid IL or missing references)
			//IL_0019: Unknown result type (might be due to invalid IL or missing references)
			//IL_001f: Unknown result type (might be due to invalid IL or missing references)
			canvasNormalizedPosition = default(Vector2);
			markerRotation = default(float);
			isInVisibleZone = default(bool);
			return default(Vector2);
		}

		private float GetDistance(IMarkerModel markerModel)
		{
			return 0f;
		}

		private void UpdateMarkerAlpha(int distance, bool inScreen, Vector2 canvasNormalizedPosition, MarkerView view, IMarkerModel markerModel, out bool isVisible, out bool isVisibleByAlpha)
		{
			isVisible = default(bool);
			isVisibleByAlpha = default(bool);
		}

		private float FadeAlpha(float currentAlpha, float fadeTime, float minAlpha = 0f)
		{
			return 0f;
		}

		private float IncreaseAlpha(float currentAlpha, float fadeTime, float maxAlpha = 1f)
		{
			return 0f;
		}

		private float UpdateAlphaWithAim(Vector2 canvasNormalizedPosition, float currentAlpha)
		{
			return 0f;
		}
	}
}
