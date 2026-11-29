using Game.Locations.BuildingDifficulty;
using UnityEngine;

namespace Game.Battle.Map;

public class BuildingPartyMapMarkerModel : BuildingMapMarkerModel, IPartyMapMarkerModel
{
	public int PartyIndex { get; }

	public BuildingPartyMapMarkerModel(Vector3 position, Vector3 playerOwnMarkerPosition, MapBuildingDescription buildingDescription, MapMarkerType markerType, BuildingOwner buildingOwner, BuildingProtector buildingProtector, int partyIndex)
		: base(default, default, null, MapMarkerType.Player, null, null)
	{
		//IL_0003: Unknown result type (might be due to invalid IL or missing references)
		//IL_0009: Unknown result type (might be due to invalid IL or missing references)
		//IL_000c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0012: Unknown result type (might be due to invalid IL or missing references)
	}
}
