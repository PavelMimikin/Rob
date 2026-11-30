using System;
using Game.Global.ModalDialog.Views;
using UnityEngine.InputSystem;
using UnityEngine.Localization;

namespace Game.Global.ModalDialog.Button
{
	public class ButtonModel
	{
		public LocalizedString Text { get; private set; }

		public Action OnButtonClick { get; private set; }

		public InputAction HintInputAction { get; private set; }

		public Func<bool> Validator { get; private set; }

		public bool IsLoadingCircleActive { get; private set; }

		public bool IsModelActive { get; private set; }

		public bool IsInteractable { get; private set; }

		public ConfirmationMode ConfirmationMode { get; private set; }

		public ModalDialogView.PrimaryButtonMode PrimaryButtonMode { get; private set; }

		public bool IsHover { get; set; }

		public void Set(LocalizedString text, Action action, InputAction hintInputAction, Func<bool> validator, ConfirmationMode confirmationMode, ModalDialogView.PrimaryButtonMode primaryButtonMode = ModalDialogView.PrimaryButtonMode.Primary)
		{
		}

		public void SetLoadingCircle(bool isLoadingCircleActive)
		{
		}

		public void SetInteractable(bool isInteractable)
		{
		}
	}
}
