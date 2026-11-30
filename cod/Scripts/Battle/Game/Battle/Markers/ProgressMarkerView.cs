using Content.ContentWrappers;
using UnityEngine;
using UnityEngine.UI;
using Utils.UiState;

namespace Game.Battle.Markers
{
	public class ProgressMarkerView : MonoBehaviour, IComponentContent
	{
		[SerializeField]
		private Image _progressImage;

		[SerializeField]
		private StateGroup _progressState;

		[field: SerializeField]
		public MarkerView MarkerView { get; private set; }

		public void SetProgressState(bool isComplete)
		{
		}

		public void SetProgress(float value)
		{
		}

		public void ResetOnDisposeContent()
		{
		}
	}
}
