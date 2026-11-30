using Game.Locations.BuildingDifficulty;
using UnityEngine;

namespace Game.Battle.Map
{
	public interface IBuildingMapMarkerModel : IMapMarkerModel
	{
		Vector3 PlayerOwnMarkerPosition { get; }

		MapBuildingDescription BuildingDescription { get; }

		BuildingOwner BuildingOwner { get; }

		BuildingProtector BuildingProtector { get; }
	}
}
