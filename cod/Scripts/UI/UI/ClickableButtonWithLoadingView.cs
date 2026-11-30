using UnityEngine;
using UnityEngine.Localization;
using UnityEngine.Localization.Components;
using Utils.UiState;

namespace UI
{
	public class ClickableButtonWithLoadingView : MonoBehaviour
	{
		private enum ButtonState
		{
			Loading = 0,
			TimerAndText = 1,
			Text = 2
		}

		[SerializeField]
		private GameObject _hotKeyParent;

		[SerializeField]
		private EnumStateElement<ButtonState> _buttonState;

		[SerializeField]
		private BaseDateView _timer;

		[SerializeField]
		private LocalizeStringEvent[] _texts;

		[SerializeField]
		private HighlightAnimationView _highlightAnimationView;

		[field: SerializeField]
		public CompositeButtonView Button { get; private set; }

		[field: SerializeField]
		public HoldPointerButtonView HoldPointer { get; private set; }

		public void SetHotKeyActive(bool isActive)
		{
		}

		public void SetLoadingState()
		{
		}

		public void SetSimpleState()
		{
		}

		public void SetTimerState()
		{
		}

		public void SetTimer(long time, TimeSetDescription.TimeFormat format)
		{
		}

		public void SetTimer(long time)
		{
		}

		public void SetLocalize(LocalizedString localize)
		{
		}

		public void SetInteractable(bool isActive, bool instantly = false)
		{
		}

		public void SetHighlightedState(bool isHighlighted)
		{
		}
	}
}
