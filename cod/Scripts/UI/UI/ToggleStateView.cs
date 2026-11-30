using UnityEngine;
using Utils.UiState;

namespace UI
{
	public class ToggleStateView : MonoBehaviour
	{
		private const int _inactive = 0;

		private const int _active = 1;

		[SerializeField]
		private StateGroup _stateGroup;

		[field: SerializeField]
		public GameObject Container { get; private set; }

		[field: SerializeField]
		public CompositeButtonView ButtonView { get; private set; }

		public bool IsClicked
		{
			get
			{
				return false;
			}
		}

		public bool IsTriggered
		{
			get
			{
				return false;
			}
		}

		public void SetToggleActive(bool isActive)
		{
		}

		public void SetToggleNextState()
		{
		}

		public void SetInteractable(bool isInteractable)
		{
		}
	}
}
