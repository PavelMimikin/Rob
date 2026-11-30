using System;
using System.Runtime.CompilerServices;
using Core.Updater;
using Inputs;

namespace Game.HardwareWarningDialog
{
	public class HardwareWarningInputActionUpdater : IInputHandler
	{
		private readonly HardwareWarningDialogModel _model;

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

		public HardwareWarningInputActionUpdater(HardwareWarningDialogModel model, HardwareWarningDialogView view)
		{
		}

		private void OnQuitButtonClicked()
		{
		}

		private void OnContinueButtonClicked()
		{
		}
	}
}
