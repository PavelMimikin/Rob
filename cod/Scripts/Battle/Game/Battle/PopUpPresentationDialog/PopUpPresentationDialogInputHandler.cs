using System;
using System.Runtime.CompilerServices;
using Core;
using Core.Updater;
using Inputs;

namespace Game.Battle.PopUpPresentationDialog
{
	public class PopUpPresentationDialogInputHandler : IInputHandler
	{
		private readonly PopUpPresentationDialogModel _dialogModel;

		[CompilerGenerated]
		private readonly ValueTuple<InputMask, IUpdater>[] _003CHandlers_003Ek__BackingField;

		public ValueTuple<InputMask, IUpdater>[] Handlers
		{
			[CompilerGenerated]
			get
			{
				return _003CHandlers_003Ek__BackingField;
			}
		}

		public InputHandlerPriority Priority
		{
			get
			{
				return InputHandlerPriority.Common;
			}
		}

		public PopUpPresentationDialogInputHandler(PopUpPresentationDialogModel dialogModel, InputActions inputActions, PopUpPresentationDialogView dialogView, IRegisterDisposable registerDisposable)
		{
		}

		private void CloseDialog()
		{
		}
	}
}
