using System.Collections.Generic;
using Models.References.Building;
using Models.References.Location;
using Models.References.VigilantNpc;
using UnityEngine;

namespace Game.Locations.BuildingDifficulty
{
	public class MapBuildingsModel
	{
		private readonly LocationDescription _locationDescription;

		private readonly Dictionary<LocationBuildingDescription, MapBuildingView> _mapBuildings;

		private readonly Dictionary<Vector3, MapBuildingView> _mapBuildingsByPositions;

		private readonly Dictionary<int, LocationBuildingDescription> _buildingByEntity;

		private readonly Dictionary<int, LocationVigilantNpcDescription> _npcByEntity;

		public MapBuildingsModel(LocationScreenViewModel locationScreenViewModel, LocationDescription locationDescription)
		{
		}

		private LocationBuildingDescription GetKey(LocationMapBuildingView view)
		{
			return null;
		}

		public bool TryGetBuildingDescription(int entityId, out LocationBuildingDescription buildingDescription)
		{
			buildingDescription = null;
			return false;
		}

		public bool TryGetNpcDescription(int entityId, out LocationVigilantNpcDescription npcDescription)
		{
			npcDescription = null;
			return false;
		}

		public bool TryGetMapBuildingView(LocationBuildingDescription buildingDescription, out MapBuildingView mapBuildingView)
		{
			mapBuildingView = null;
			return false;
		}

		public bool TryGetMapBuildingView(Vector3 position, out MapBuildingView mapBuildingView)
		{
			mapBuildingView = null;
			return false;
		}
	}
}
