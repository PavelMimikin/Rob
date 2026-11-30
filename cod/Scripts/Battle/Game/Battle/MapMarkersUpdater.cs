using System;
using System.Collections.Generic;
using Content;
using Content.Disposable;
using Core;
using Core.Updater;
using Framework.Core.Now;
using Game.Battle.Map;
using Game.Battle.Markers;
using Game.Battle.ZoomLevel;
using Game.Global.Party;
using Game.Global.UserColor;
using Game.Locations;
using Inputs;
using UnityEngine;
using Utils.MinimapRenderer;

namespace Game.Battle
{
	public class MapMarkersUpdater : IUpdater
	{
		private const float _eps = 0.001f;

		private readonly MapConfigModel _mapConfigModel;

		private readonly MapMeshView _mapMeshView;

		private readonly BattleScreenContent _battleScreenContent;

		private readonly UserColorViewDescriptions _userColorViewDescriptions;

		private readonly MapMarkersModel _mapMarkersModel;

		private readonly MapMarkerViewDescriptions _mapMarkerViewDescriptions;

		private readonly MarkerFadeByTimerViewDescription _markerFadeByTimerViewDescription;

		private readonly ColorPartyViewDescription _colorPartyViewDescription;

		private readonly INow _time;

		private readonly IBattleEntitiesModel _battleEntitiesModel;

		private readonly IComponentInstantiateContent<MapMarkerSelectionView> _selectionTemplate;

		private readonly float _sqrRange;

		private readonly float _sqrHeightCheckRange;

		private readonly ZoomLevelActions _zoomLevelActions;

		private readonly MinimapRenderersModel _minimapRenderersModel;

		private readonly List<Renderer> _visibleRenderersForMap;

		private readonly HashSet<Renderer> _staticMarkerRenderers;

		private readonly List<Renderer> _visibleSubRenderersForMinimapOnCurrentMarker;

		private readonly float _fullmapScale;

		private readonly float _minimapScale;

		private readonly float _iconScaleOnBorder;

		private readonly bool _isKeyboardMouseDevice;

		private float _cameraSize;

		private bool? _isMinimap;

		private IDisposableContent<MapMarkerSelectionView> _activeSelection;

		private IMapMarkerModel _selectedMarker;

		private bool _isSelectedMarkerVisible;

		private bool _newIsMinimap;

		private MapConfigVariance _config;

		private bool _mapChanged;

		public MapMarkersUpdater(BattleModel battleModel, MapMeshView mapMeshView, BattleScreenContent battleScreenContent, UserColorViewDescriptions userColorViewDescriptions, DeviceModel deviceModel, IRegisterDisposable registerDisposable)
		{
		}

		public void Update()
		{
		}

		private void RemoveMarkerUpdate()
		{
		}

		private void RemoveMarkerView(MapMarkerView view, IDisposable content)
		{
		}

		private void AddMarkerUpdate()
		{
		}

		private ValueTuple<MapMarkerView, IDisposable> CreateMarker(IMapMarkerModel model, MapMarkerViewDescription viewDescription)
		{
			return default(ValueTuple<MapMarkerView, IDisposable>);
		}

		private bool IsManualRotation(bool isManualRotation)
		{
			return false;
		}

		private Color GetColor(IMapMarkerModel model, MapMarkerViewDescription viewDescription)
		{
			//IL_0002: Unknown result type (might be due to invalid IL or missing references)
			//IL_0008: Unknown result type (might be due to invalid IL or missing references)
			return default(Color);
		}

		private void StaticMarkerUpdater()
		{
		}

		private void DynamicMarkersUpdater()
		{
		}

		private bool AddRenderer(MapMarkerView view, bool stackOnBorder)
		{
			return false;
		}

		private void UpdateMarkerSelection()
		{
		}

		public void ClearSelection()
		{
		}

		private void UpdateSelectionTransform(MapMarkerViewData viewData)
		{
		}

		private void UpdateRotation(MapMarkerView view, MapMarkerViewDescription viewDescription)
		{
		}

		private void UpdateHeightMarker(IMapMarkerModel model, MapMarkerView view, bool isVisible)
		{
		}

		private void TimerAlphaUpdate(TimerAlphaMapMarkerModel model, MapMarkerView view, MapMarkerViewDescription viewDescription)
		{
		}

		private void ScaleMarkerUpdate(MapMarkerView view, MapMarkerViewDescription viewDescription, bool forceUpdate = false)
		{
		}

		private bool UpdateFarMarker(MapMarkerView view, IMapMarkerModel model, MapMarkerViewDescription markerViewDescription, Vector3 position, Quaternion minimapRotation, Quaternion minimapInversedRotation, Vector3 minimapPosition, bool isThisMarkerSelected)
		{
			return false;
		}

		private void CheckAndSetupCustomIconOnMinimapBorder(MapMarkerView view, IMapMarkerModel model, MapMarkerViewDescription viewDescription, bool stuckToBorder)
		{
		}

		private ValueTuple<bool, Vector3> GetPos(Vector3 markerPosition, Vector3 centerPosition, Quaternion minimapRotation, Quaternion minimapInversedRotation)
		{
			return default(ValueTuple<bool, Vector3>);
		}

		private void UpdateMarkerVisibility(IMapMarkerModel mapMarkerModel, MapMarkerView mapMarkerView, MapMarkerViewDescription mapMarkerViewDescription)
		{
		}

		private bool IsOutOfViewport(Vector2 position, out Vector2 borderPos)
		{
			//IL_0001: Unknown result type (might be due to invalid IL or missing references)
			borderPos = default(Vector2);
			return false;
		}

		private static float InverseLerp(float a, float b, float value)
		{
			return 0f;
		}

		private Quaternion GetTurningRotation(float angle)
		{
			//IL_0002: Unknown result type (might be due to invalid IL or missing references)
			//IL_0008: Unknown result type (might be due to invalid IL or missing references)
			return default(Quaternion);
		}
	}
}
