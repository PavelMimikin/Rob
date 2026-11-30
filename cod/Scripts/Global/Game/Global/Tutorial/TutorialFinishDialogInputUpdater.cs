using System;
using System.Runtime.CompilerServices;
using Core.Updater;
using Inputs;

namespace Game.Global.Tutorial
{
	public class TutorialFinishDialogInputUpdater : IInputHandler
	{
		private readonly TutorialFinishDialogModel _dialogModel;

		[CompilerGenerated]
		private readonly ValueTuple<InputMask, IUpdater>[] _003CHandlers_003Ek__BackingField;

		public InputHandlerPriority Priority
		{
			get
			{
				return InputHandlerPriority.Common;
			}
		}

		public ValueTuple<InputMask, IUpdater>[] Handlers
		{
			[CompilerGenerated]
			get
			{
				return _003CHandlers_003Ek__BackingField;
			}
		}

		public TutorialFinishDialogInputUpdater(TutorialFinishDialogView dialogView, InputActions inputActions, TutorialFinishDialogModel dialogModel)
		{
		}

		private void OnClose()
		{
		}
	}
}
