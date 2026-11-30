using UnityEngine;
using Utils.UiState;

namespace Game.Battle.Markers.Spectator
{
	public class SpectatorMarkerView : MarkerView
	{
		[SerializeField]
		private SpectatorIconMarkerView _iconMarkerView;

		[SerializeField]
		private SpectatorProgressMarkerView _progressMarkerView;

		[Space]
		[SerializeField]
		private EnumStateElement<SpectatorState> _spectatorStateElement;

		[SerializeField]
		private float _scaleDistance;

		[SerializeField]
		private float _minScale;

		[SerializeField]
		private float _maxScale;

		private SpectatorState _spectatorState;

		private bool _isInScreen;

		private bool _isProgressFinished;

		public void SetSpectatorState(SpectatorState state)
		{
		}

		public void SetIsInScreen(bool state)
		{
		}

		public void SetProgress(float progress, bool isFinished)
		{
		}

		public void SetScaleByDistance(float distance)
		{
		}

		public void ResetView()
		{
		}

		private void ActivateRequiredMarker()
		{
		}
	}
}
