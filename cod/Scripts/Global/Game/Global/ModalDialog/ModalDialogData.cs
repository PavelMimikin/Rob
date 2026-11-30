using System;
using System.Collections.Generic;
using Core.Updater;
using Game.Global.ModalDialog.Button;
using Game.Global.ModalDialog.Checkbox;
using Game.Global.ModalDialog.Countdown;
using UnityEngine.Localization;

namespace Game.Global.ModalDialog
{
	public class ModalDialogData
	{
		public LocalizedString Title;

		public ButtonModel PrimaryButton;

		public ButtonModel SecondaryButton;

		public long PrimaryButtonCooldownTimeLeft;

		public ModalCheckboxModel ModalCheckboxModel;

		public ModalCountdownModel ModalCountdownModel;

		public readonly List<ModalComponentModel> ModalComponentModels;

		public List<IUpdater> AdditionalUpdaters;

		public Func<bool> DialogValidation;

		public Action OnCloseClick;

		public Action OnClosedAction;

		public bool HasCloseDialogButton;

		public bool IsPlayCloseSound;

		public bool IsPlayCloseSoundOnPrimaryButton;

		public bool IsPlayCloseSoundOnSecondaryButton;
	}
}
