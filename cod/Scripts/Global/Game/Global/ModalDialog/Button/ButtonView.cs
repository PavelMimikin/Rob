using UI;
using UnityEngine;
using UnityEngine.Localization;
using UnityEngine.Localization.Components;
using Utils.UiState;

namespace Game.Global.ModalDialog.Button
{
	public class ButtonView : MonoBehaviour
	{
		[SerializeField]
		private StateElementBase _holdButtonState;

		[SerializeField]
		private HighlightAnimationView _highlightAnimationView;

		private bool _isLoadingCircleActive;

		[field: SerializeField]
		public CompositeButtonView Button { get; private set; }

		[field: SerializeField]
		public HoldPointerButtonView HoldButton { get; private set; }

		[field: SerializeField]
		public LocalizeStringEvent Text { get; private set; }

		[field: SerializeField]
		public GameObject LoadingCircle { get; private set; }

		public void SetButton(bool isInteractable, LocalizedString localizedString)
		{
		}

		public void SetLoadingCircle(bool isLoadingCircleActive)
		{
		}

		public void Clear()
		{
		}

		public void SetHoldView(bool isHolderMode)
		{
		}

		public void SetHighlightedState(bool isHighlighted)
		{
		}
	}
}
