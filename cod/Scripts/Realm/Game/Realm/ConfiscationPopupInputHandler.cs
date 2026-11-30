using System;
using System.Runtime.CompilerServices;
using Core.Updater;
using Game.Global;
using Inputs;
using UI;

namespace Game.Realm
{
	public class ConfiscationPopupInputHandler : IInputHandler
	{
		private readonly ConfiscationModel _confiscationModel;

		private readonly ConfiscationPopupModel _confiscationPopupModel;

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

		public ConfiscationPopupInputHandler(ConfiscationModel confiscationModel, ConfiscationPopupModel confiscationPopupModel, InputActions inputActions, HoldPointerButtonView pointerButtonView)
		{
		}

		private void CloseDialog()
		{
		}
	}
}
