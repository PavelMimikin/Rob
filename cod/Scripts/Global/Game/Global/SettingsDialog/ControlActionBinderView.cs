using UI;
using UnityEngine;
using UnityEngine.Localization.Components;
using Utils.UiState;

namespace Game.Global.SettingsDialog
{
	public class ControlActionBinderView : MonoBehaviour
	{
		[SerializeField]
		private StateGroup _interactableStateGroup;

		[field: SerializeField]
		public LocalizeStringEvent LocalizeStringEvent { get; set; }

		[field: SerializeField]
		public ControlActionBinderButton PrimaryButtonView { get; private set; }

		[field: SerializeField]
		public ControlActionBinderButton SecondaryButtonView { get; private set; }

		[field: SerializeField]
		public CompositeButtonView DeleteButton { get; private set; }

		[field: SerializeField]
		public GameObject Warning { get; private set; }

		public void SetInteractable(bool isInteractable)
		{
		}
	}
}
