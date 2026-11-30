using UnityEngine;
using UnityEngine.UI;
using Utils.UiState;

namespace Game.Battle.Markers.Spectator
{
	public class SpectatorProgressMarkerView : MonoBehaviour
	{
		private const float _signalThreshold = 0.9f;

		[SerializeField]
		private Image _image;

		[SerializeField]
		private StateGroup _iconState;

		[SerializeField]
		private StateGroup _stateGroupProgress;

		private SpectatorProgressState _progressState;

		private float _progress;

		public void SetState(SpectatorState state)
		{
		}

		public void SetProgress(float progress)
		{
		}

		private void UpdateProgressState()
		{
		}

		public void ResetView()
		{
		}
	}
}
