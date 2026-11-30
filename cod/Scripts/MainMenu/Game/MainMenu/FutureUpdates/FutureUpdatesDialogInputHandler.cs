using System;
using System.Runtime.CompilerServices;
using Core.Updater;
using Game.Shared.Models;
using Inputs;

namespace Game.MainMenu.FutureUpdates
{
	public class FutureUpdatesDialogInputHandler : IInputHandler
	{
		[CompilerGenerated]
		private readonly ValueTuple<InputMask, IUpdater>[] _003CHandlers_003Ek__BackingField;

		private readonly FutureUpdatesDialogModel _dialogModel;

		private readonly GlobalUISoundModel _uiSoundModel;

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

		public FutureUpdatesDialogInputHandler(FutureUpdatesDialogModel dialogModel, GlobalUISoundModel uiSoundModel, FutureUpdatesDialogView view, InputActions inputActions)
		{
		}

		private void OnClose()
		{
		}
	}
}
