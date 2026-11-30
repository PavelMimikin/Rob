using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using Core.Updater;
using Inputs;

namespace Game.Global.ModalDialog.InputHandlers
{
	public class ModalDialogTouchInputHandler : IInputHandler
	{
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

		public ModalDialogTouchInputHandler(ModalDialogData modalDialogModel, ModalDialogView view, List<IUpdater> inputUpdatersFromComponents)
		{
		}
	}
}
