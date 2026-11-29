using UnityEngine;

namespace Game.Battle.Map;

public class StaticPartyMemberMapMarkerModel : StaticMapMarkerModel, IPartyMapMarkerModel
{
	public int PartyIndex { get; }

	public StaticPartyMemberMapMarkerModel(Vector3 position, MapMarkerType markerType, int partyIndex)
		: base(default, MapMarkerType.Player)
	{
		//IL_0003: Unknown result type (might be due to invalid IL or missing references)
		//IL_0009: Unknown result type (might be due to invalid IL or missing references)
	}
}
