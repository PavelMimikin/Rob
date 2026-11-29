using System.Collections.Generic;
using Game.Global.Party;
using UnityEngine;

namespace Game.Battle.Map;

public class VehicleMapMarkerView : MapMarkerView
{
	[SerializeField]
	private ColorPartyViewDescription _colorPartyViewDescription;

	[SerializeField]
	private float _partyArrowsSpacing;

	[Space]
	[Header("References")]
	[SerializeField]
	private GameObject _seatsContainer;

	[SerializeField]
	private List<SpriteRenderer> _seatViews;

	private int _activeCount;

	public List<SpriteRenderer> ActiveSeatRenderers { get; }

	public void SetSeats(List<int> seats)
	{
	}

	private void RecenterMarkers()
	{
	}

	[ContextMenu("SetMarkersPositions")]
	private void SetMarkersPositions()
	{
	}
}
