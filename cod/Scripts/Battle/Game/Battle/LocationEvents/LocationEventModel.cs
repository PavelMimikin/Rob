using System.Collections.Generic;
using System.Numerics;
using Game.Battle.Map;
using Models.References;
using Models.References.Battle;
using Models.References.Building;

namespace Game.Battle.LocationEvents
{
	public class LocationEventModel
	{
		public class LocationEventMarkerPositionModel
		{
			public Vector3 Position { get; private set; }

			public bool IsCargoPosition { get; private set; }

			public LocationEventMarkerPositionModel(Vector3 position, bool isCargoPosition)
			{
			}
		}

		public bool HasEvent { get; private set; }

		public LocationEventDescription Description { get; private set; }

		public PlayerRoleDescription PlayerRole { get; private set; }

		public long StartEventTime { get; private set; }

		public long EndEventTime { get; private set; }

		public long EndPrepareTime { get; private set; }

		public List<LocationEventMarkerPositionModel> EventPositions { get; set; }

		public MapMarkerType Marker { get; private set; }

		public LocationBuildingDescription BuildingOwnerDescription { get; set; }

		public bool CreateStartNotification { get; set; }

		public int EntityId { get; set; }

		public void SetEvent(LocationEventDescription description, PlayerRoleDescription playerRole, MapMarkerType marker, long startEventTime, long endPrepareTime, long endEventTime)
		{
		}

		public void ClearEvent()
		{
		}
	}
}
