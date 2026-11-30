using System;
using System.Runtime.CompilerServices;
using Core.Updater;
using Inputs;

namespace Game.Global.LandOwnership
{
	public class LandOwnershipInputHandler : IInputHandler
	{
		private readonly LandOwnershipDialogModel _dialogModel;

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

		public LandOwnershipInputHandler(GlobalModel globalModel, LandOwnershipDialogModel dialogModel, InputActions inputActions, LandOwnershipDialogView view)
		{
		}

		private void CloseDialog()
		{
		}
	}
}
