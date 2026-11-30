using UnityEngine;
using Utils.TweenAnimation;
using Utils.UiState;

namespace Game.Battle.Ui
{
	public class BecomeRobberPanelHighlightView : MonoBehaviour
	{
		private const int _active = 0;

		private const int _inactive = 1;

		[SerializeField]
		private TweenAnimation _highlightAimation;

		[SerializeField]
		private StateGroup _interactableState;

		public void PlayHighlight()
		{
		}

		public void ResetHighlight()
		{
		}

		public void SetInteractable(bool value)
		{
		}

		private void OnDisable()
		{
		}
	}
}
