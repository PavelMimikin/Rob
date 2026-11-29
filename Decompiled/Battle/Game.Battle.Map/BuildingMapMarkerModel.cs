using System.Runtime.CompilerServices;
using Game.Locations.BuildingDifficulty;
using UnityEngine;

namespace Game.Battle.Map;

public class BuildingMapMarkerModel : IBuildingMapMarkerModel, IMapMarkerModel
{
	public Vector3 Position
	{
		[CompilerGenerated]
		get
		{
			//IL_0001: Unknown result type (might be due to invalid IL or missing references)
			return field;
		}
	}

	public Vector3 PlayerOwnMarkerPosition
	{
		[CompilerGenerated]
		get
		{
			//IL_0001: Unknown result type (might be due to invalid IL or missing references)
			return field;
		}
	}

	public MapMarkerType MarkerType { get; }

	public BuildingOwner BuildingOwner { get; }

	public BuildingProtector BuildingProtector { get; }

	public MapBuildingDescription BuildingDescription { get; }

	public BuildingMapMarkerModel(Vector3 position, Vector3 playerOwnMarkerPosition, MapBuildingDescription buildingDescription, MapMarkerType markerType, BuildingOwner buildingOwner, BuildingProtector buildingProtector)
	{
	}
}
