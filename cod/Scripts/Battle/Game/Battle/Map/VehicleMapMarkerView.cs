using System.Collections.Generic;
using System.Runtime.CompilerServices;
using Game.Global.Party;
using UnityEngine;

namespace Game.Battle.Map
{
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

		[CompilerGenerated]
		private readonly List<SpriteRenderer> _003CActiveSeatRenderers_003Ek__BackingField;

		private int _activeCount;

		public List<SpriteRenderer> ActiveSeatRenderers
		{
			[CompilerGenerated]
			get
			{
				return _003CActiveSeatRenderers_003Ek__BackingField;
			}
		}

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
}
