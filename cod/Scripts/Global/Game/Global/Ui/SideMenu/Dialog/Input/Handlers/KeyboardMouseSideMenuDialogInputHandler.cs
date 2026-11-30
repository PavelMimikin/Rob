using System;
using System.Runtime.CompilerServices;
using Core.Updater;
using Game.Common;
using Game.Global.UI.SideMenu.Dialog.View;
using Game.Shared.Models.Screens;
using Inputs;
using UnityEngine.Localization;

namespace Game.Global.UI.SideMenu.Dialog.Input.Handlers
{
	public class KeyboardMouseSideMenuDialogInputHandler : IInputHandler
	{
		private readonly IScreenModel _dialogModel;

		private readonly GlobalModel _globalModel;

		private readonly CommunityReferenceDescription _communityReferenceDescription;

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

		public KeyboardMouseSideMenuDialogInputHandler(KeyboardSideMenuDialogView sideMenuDialogView, GlobalModel globalModel, InputActions inputActions, LocalizedString playerUidCopiedLocalizedString, CommunityReferenceDescription communityReferenceDescription, GlobalScreenContent globalScreenContent)
		{
		}

		private void CloseSideMenuDialog()
		{
		}

		private void JoinDiscord()
		{
		}
	}
}
