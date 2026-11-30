using System;
using Game.Battle.EntityModel.Water;
using Game.Battle.ZoomLevel;
using Inputs;
using Models.Models.PlayerMapMark;
using Models.References.Location;
using UnityEngine;
using Utils.Geometry;

namespace Game.Battle.Map
{
	public class MapAreaCalculate
	{
		private const float _cmpCustomMarkerFactor = 1.25f;

		private const float _scaleFactor = 0.0625f;

		private const float _maxDistance = 200f;

		private const float _yOffset = 100f;

		private readonly PlayerMapMarkModel _playerMapMarkModel;

		private readonly MapMarkersModel _mapMarkersModel;

		private readonly MapConfigModel _mapConfigModel;

		private readonly WorldWaterZonesClientModel _worldWaterZonesModel;

		private readonly ZoomLevelActions _zoomLevelActions;

		private readonly DeviceModel _deviceModel;

		private readonly LocationDescription _locationDescription;

		private readonly MapMarkerViewDescriptions _mapMarkerViewDescriptions;

		private readonly float _raycastYPos;

		private readonly float _groundNullLevelYPos;

		private readonly RaycastHit[] _raycastResult;

		private OrientedBoundingBox[] _waterZonesOrientedBoundingBoxesBuffer;

		public MapAreaCalculate(BattleModel battleModel, MapMarkerViewDescriptions mapMarkerViewDescriptions, DeviceModel deviceModel)
		{
		}

		public bool TryGetBuilding(Vector2 pointPos, out IBuildingMapMarkerModel buildingMapMarkerModel)
		{
			buildingMapMarkerModel = null;
			return false;
		}

		public bool TryGetMapInfoMarkerModel(Vector2 pointPos, out IMapMarkerModel mapInfoMarkerModel)
		{
			mapInfoMarkerModel = null;
			return false;
		}

		public bool IsClickOldMark(Vector2 pointPos)
		{
			return false;
		}

		public bool TryGetMarker(Vector2 pointPos, out IMapMarkerModel outMapMarkerModel)
		{
			outMapMarkerModel = null;
			return false;
		}

		public Vector3 CreateMarkerPoint(Vector3 position, Dimension dimension)
		{
			//IL_0002: Unknown result type (might be due to invalid IL or missing references)
			//IL_0008: Unknown result type (might be due to invalid IL or missing references)
			return default(Vector3);
		}

		private Vector3 CorrectWater(Vector3 point)
		{
			//IL_0002: Unknown result type (might be due to invalid IL or missing references)
			//IL_0008: Unknown result type (might be due to invalid IL or missing references)
			return default(Vector3);
		}

		private float GetScaleSqr(MapMarkerType markerType)
		{
			return 0f;
		}

		private Span<OrientedBoundingBox> GetWaterZonesOrientedBoundingBoxesBuffer(int length)
		{
			//IL_0002: Unknown result type (might be due to invalid IL or missing references)
			//IL_0008: Unknown result type (might be due to invalid IL or missing references)
			return default(Span<OrientedBoundingBox>);
		}
	}
}
