using System;
using System.Runtime.CompilerServices;
using Core.Updater;
using Game.Shared.Models;
using Inputs;

namespace Game.Global.PopupNotificationDialog
{
	public class PopupNotificationDialogInputHandler : IInputHandler
	{
		private readonly PopupNotificationDialogModel _popupNotificationDialogModel;

		private readonly GlobalUISoundModel _uiSoundModel;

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

		public PopupNotificationDialogInputHandler(PopupNotificationDialogModel popupNotificationDialogModel, PopupNotificationDialogView view, InputActions inputActions, GlobalUISoundModel uiSoundModel)
		{
		}

		private void Accept()
		{
		}

		private void Decline()
		{
		}
	}
}
