using UnityEngine;

namespace Game.Battle.Markers
{
	public class GrenadeMarkerView : MarkerView
	{
		[SerializeField]
		private GameObject _inScreenView;

		[SerializeField]
		private GameObject _outScreenView;

		private bool _isInScreen;

		private void Start()
		{
		}

		public void SetIsInScreen(bool state)
		{
		}

		private void ActivateRequiredMarker()
		{
		}
	}
}
