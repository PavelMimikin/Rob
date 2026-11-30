using System;
using Core.Updater;
using Game.Global;
using Game.Global.CharacterCustomization;
using Game.Global.SkinCenter;
using Game.Global.SkinCenter.UI.Models;
using Game.Global.UI.SkinCenter;
using Game.UI;
using Inputs;
using Network.Connection;

namespace Game.MainMenu.SkinCenter
{
	public class KeyboardCharacterCustomizationDialogInputHandler : IInputHandler
	{
		private readonly GlobalModel _globalModel;

		private readonly SkinCenterDialogModel _dialogModel;

		private readonly ValueTuple<InputMask, IUpdater>[] _handlers;

		private readonly ValueTuple<InputMask, IUpdater>[] _emptyHandlers;

		public ValueTuple<InputMask, IUpdater>[] Handlers
		{
			get
			{
				return null;
			}
		}

		public InputHandlerPriority Priority
		{
			get
			{
				return InputHandlerPriority.Common;
			}
		}

		public KeyboardCharacterCustomizationDialogInputHandler(GlobalModel globalModel, Action showQuitDialog, SkinCenterDialogModel dialogModel, SkinCenterSceneModel skinCenterSceneModel, KeyboardCharacterCustomizationDialogView view, InputActions inputActions, IRoomConnection regionUserConnection, ClickableItemsModel<SkinCenterTab> clickableTabsModel, SkinCenterModel skinCenterModel)
		{
		}

		private void Confirm()
		{
		}

		private void OnSettingsClicked()
		{
		}
	}
}
