using Game.Battle.Markers.Views;
using UnityEngine;
using UnityEngine.UI;
using Utils.UiState;

namespace Game.Battle.Markers.Markers3D.View
{
	public class CargoWorkbenchMarker3DView : Marker3DView
	{
		public enum CargoWorkbenchMarkerState
		{
			Done = 0,
			InProgress = 1
		}

		[SerializeField]
		private Image _icon;

		[Space]
		[SerializeField]
		[EnumInfo(typeof(CargoWorkbenchMarkerState))]
		private EnumStateElement<CargoWorkbenchMarkerState> _stateGroup;

		[field: SerializeField]
		public MarkerTimerView TimerView { get; private set; }

		public void SetIcon(Sprite icon)
		{
		}

		public void SetState(CargoWorkbenchMarkerState state)
		{
		}

		protected override void ResetContent()
		{
		}
	}
}
