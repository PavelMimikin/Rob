using System.Numerics;
using Core;
using Core.Updater;
using Game.Battle.Markers;
using Models.MathUtils;
using Models.Models.LocationSafeDoor;
using Models.References.Building;

namespace Game.Battle.Entities.SafeDoor
{
	public class SafeDoorHudMarkerUpdater : IUpdater
	{
		private readonly MarkersModel _markersModel;

		private readonly IBattleEntitiesModel _battleEntitiesModel;

		private readonly LocationSafeDoorModel _locationSafeDoorModel;

		private readonly Vector3 _locationBuildingPosition;

		private readonly AABB _buildingAABB;

		private IMarkerModel _markerModel;

		private bool HasMarker
		{
			get
			{
				return false;
			}
		}

		public SafeDoorHudMarkerUpdater(BattleModel battleModel, LocationBuildingDescription buildingDescription, IRegisterDisposable registerDisposable)
		{
		}

		public void Update()
		{
		}
	}
}
