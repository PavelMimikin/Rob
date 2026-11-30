using UnityEngine;
using UnityEngine.UI;
using Utils.UiState;

namespace Game.Battle.Markers
{
	public class LocationEventMarkerView : MarkerView
	{
		private enum IconType
		{
			CargoDeliveryTake = 0,
			CargoDeliveryPut = 1,
			TakeCargo = 2,
			UnlockContainer = 3
		}

		[SerializeField]
		private StateGroup _preparingState;

		[SerializeField]
		private Image _preparingTimer;

		[SerializeField]
		private StateSpriteImage _icon;

		private bool _isPreparing;

		public void SetPreparingState(bool isPreparing)
		{
		}

		public void UpdateTimer(float fillAmount)
		{
		}

		public void SetIcon(Marker markerType, bool isCargoAtPosition)
		{
		}
	}
}
