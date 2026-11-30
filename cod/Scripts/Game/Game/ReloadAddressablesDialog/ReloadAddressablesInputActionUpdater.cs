using System;
using System.Runtime.CompilerServices;
using Core.Updater;
using Inputs;

namespace Game.ReloadAddressablesDialog
{
	public class ReloadAddressablesInputActionUpdater : IInputHandler
	{
		private readonly ReloadAddressablesDialogModel _model;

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

		public ReloadAddressablesInputActionUpdater(ReloadAddressablesDialogModel model, ReloadAddressablesDialogView view)
		{
		}

		private void OnOkButtonClicked()
		{
		}

		private void OnCancelButtonClicked()
		{
		}
	}
}
