using Game.Battle.Markers.Views;
using UnityEngine;
using Utils.UiState;

namespace Game.Battle.Markers.Markers3D.View
{
	public class BreachMarker3DView : Marker3DView
	{
		public enum BreachMarkerState
		{
			Idle = 0,
			InProgress = 1
		}

		[Space]
		[SerializeField]
		[EnumInfo(typeof(BreachMarkerState))]
		private EnumStateElement<BreachMarkerState> _stateGroup;

		[field: SerializeField]
		public MarkerTimerView TimerView { get; private set; }

		public void SetState(BreachMarkerState state)
		{
		}

		protected override void ResetContent()
		{
		}
	}
}
