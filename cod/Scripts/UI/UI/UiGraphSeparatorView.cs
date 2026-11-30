using TMPro;
using UnityEngine;
using Utils.TweenAnimation;
using Utils.UiState;

namespace UI
{
	public class UiGraphSeparatorView : MonoBehaviour
	{
		[SerializeField]
		private StateGroup _highlightedStateGroup;

		[SerializeField]
		private AlphaTextTweenAnimation _textAnimation;

		private bool? _isHighlighted;

		private bool? _isTextVisible;

		[field: Space]
		[field: SerializeField]
		public RectTransform TextRect { get; private set; }

		[field: SerializeField]
		public TextMeshProUGUI Text { get; private set; }

		public void SetHighlightedState(bool isHighlighted)
		{
		}

		public void SetTextVisibility(bool isVisible)
		{
		}

		public void ResetTextVisibleState()
		{
		}
	}
}
