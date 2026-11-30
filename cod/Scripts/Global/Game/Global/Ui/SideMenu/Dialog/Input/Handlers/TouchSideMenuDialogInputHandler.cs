using System;
using System.Runtime.CompilerServices;
using Core.Updater;
using Game.Common;
using Game.Global.UI.SideMenu.Dialog.View;
using Inputs;

namespace Game.Global.UI.SideMenu.Dialog.Input.Handlers
{
	public class TouchSideMenuDialogInputHandler : IInputHandler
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

		public TouchSideMenuDialogInputHandler(SideMenuDialogView sideMenuDialogView, GlobalModel globalModel, GlobalScreenContent globalScreenContent)
		{
		}
	}
}
