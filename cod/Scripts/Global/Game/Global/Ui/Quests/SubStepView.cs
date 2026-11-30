using UI;
using UnityEngine;
using UnityEngine.Localization.Components;
using Utils.UiState;

namespace Game.Global.UI.Quests
{
	public class SubStepView : MonoBehaviour
	{
		[SerializeField]
		private ToggleStateView _toggleView;

		[SerializeField]
		private StateGroup _activeStateGroup;

		[field: SerializeField]
		public LocalizeStringEvent CheckboxName { get; private set; }

		public void Show()
		{
		}

		public void Hide()
		{
		}

		public void SetActiveState(bool isActive)
		{
		}

		public void SetCompletedState(bool isCompleted)
		{
		}
	}
}
