using TMPro;
using UnityEngine;
using Utils.UiState;

namespace UI
{
	public class StepperView : MonoBehaviour
	{
		[SerializeField]
		private TextMeshProUGUI _text;

		[SerializeField]
		private StateGroup _interactableStateGroup;

		[field: SerializeField]
		public CompositeButtonView FirstButton { get; private set; }

		[field: SerializeField]
		public CompositeButtonView SecondButton { get; private set; }

		public void SetText(string value)
		{
		}

		public void SetInteractable(bool isInteractable)
		{
		}
	}
}
