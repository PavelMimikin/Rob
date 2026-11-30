using System;
using System.Collections.Generic;
using Core;
using Core.Updater;
using Game.Global.ModalDialog.Views;
using Inputs;
using UI;
using UnityEngine.InputSystem;

namespace Game.Global.ModalDialog.InputHandlers
{
	public class ModalDialogKeyboardInputHandler : IInputHandler
	{
		private readonly ModalDialogData _modalDialogModel;

		private readonly ValueTuple<InputMask, IUpdater>[] _focusedHandler;

		private readonly ValueTuple<InputMask, IUpdater>[] _idleHandler;

		private readonly InputAction _primaryHintInputAction;

		private readonly InputAction _secondaryHintInputAction;

		private readonly bool _wasPrimaryHintEnable;

		private readonly bool _wasSecondaryHintEnable;

		private bool _needRestore;

		public ValueTuple<InputMask, IUpdater>[] Handlers
		{
			get
			{
				return null;
			}
		}

		public InputHandlerPriority Priority
		{
			get
			{
				return InputHandlerPriority.Common;
			}
		}

		public ModalDialogKeyboardInputHandler(ModalDialogData modalDialogModel, ModalDialogView view, InputActions inputActions, List<IUpdater> inputUpdatersFromComponents, IRegisterDisposable registerDisposable)
		{
		}

		private void RestoreStateInputAction()
		{
		}

		private static void SetStateInputAction(InputAction inputAction, bool isEnable)
		{
		}

		private void InitButton(bool isModelActive, CompositeButtonView button, HoldPointerButtonView holdButton, Action onButtonClick, InputAction hintInputAction, ConfirmationMode confirmationMode, List<IUpdater> inputUpdatersFromComponents, bool isPlayCloseSound)
		{
		}

		private bool IsInputFieldFocused()
		{
			return false;
		}
	}
}
