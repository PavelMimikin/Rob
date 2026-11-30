using TMPro;
using UI;
using UnityEngine;
using Utils.UiState;

namespace Game.Global.SettingsDialog
{
	public class ControlActionBinderButton : MonoBehaviour
	{
		public enum BinderEmptyState
		{
			NotEmpty = 0,
			Empty = 1
		}

		[field: SerializeField]
		public ControlActionBinderView Parent { get; private set; }

		[field: SerializeField]
		public ClickButtonView Button { get; private set; }

		[field: SerializeField]
		public TMP_Text Text { get; private set; }

		[field: SerializeField]
		public StateGroup LoadingState { get; private set; }

		[field: SerializeField]
		public EnumStateElement<BinderEmptyState> EmptyState { get; private set; }

		public void SetInteractable(bool isInteractable)
		{
		}
	}
}
