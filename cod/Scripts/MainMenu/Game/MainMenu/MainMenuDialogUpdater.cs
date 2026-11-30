using Core;
using Core.Updater;
using Game.Common;
using Game.Global;
using Game.Global.UserInited;
using Game.Shared;
using Inputs;
using Network.Connection;
using UnityEngine;

namespace Game.MainMenu
{
	public class MainMenuDialogUpdater : IUpdater
	{
		private readonly IUpdater _viewUpdaters;

		private readonly IUpdater _sceneUpdater;

		public MainMenuDialogUpdater(MainMenuModalDialogFactory dialogFactory, MainMenuModel mainMenuModel, GlobalModel globalModel, MainMenuScreenContent mainMenuScreenContent, GlobalScreenContent globalScreenContent, Transform dialogContainer, IRegisterDisposable disposable, InputHandlersManager inputManager, NetworkStatusModel networkStatusModel, IInitedModel regionUserInitedModel, InputActions inputActions, IRoomConnection userRoomConnection)
		{
		}

		public void Update()
		{
		}
	}
}
