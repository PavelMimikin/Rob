using Game.Battle.Map;
using Game.Battle.Markers.Components;
using UnityEngine;

namespace Game.Battle.Markers.Markers3D.Models;

public sealed class Marker3DVehicleModel : Marker3DModel
{
	public FlagComponent IsPlayerInParty { get; }

	public PartyMemberComponent PartyMember { get; }

	public Marker3DVehicleModel(MapMarkerType markerType, Vector3 position)
		: base(MapMarkerType.Player, default)
	{
		//IL_0004: Unknown result type (might be due to invalid IL or missing references)
		//IL_000a: Unknown result type (might be due to invalid IL or missing references)
	}
}
