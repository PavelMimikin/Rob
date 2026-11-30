using UI;
using UnityEngine;
using UnityEngine.Localization;
using UnityEngine.Localization.Components;

namespace Game.HardwareWarningDialog
{
	public class HardwareWarningDialogView : MonoBehaviour
	{
		[SerializeField]
		private LocalizeStringEvent _description;

		[field: SerializeField]
		public ClickButtonView QuitButton { get; private set; }

		[field: SerializeField]
		public ClickButtonView ContinueButton { get; private set; }

		public void SetDescription(LocalizedString description)
		{
		}

		public void SetContinueInteractable(bool isInteractable)
		{
		}

		public void SetActive(bool isActive)
		{
		}
	}
}
