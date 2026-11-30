using System.Collections.Generic;
using Core;
using Core.Updater;
using Game.Common;
using Game.Global;
using Game.Global.UserInited;
using Inputs;
using Network.Connections;
using UnityEngine;

namespace Game.MainMenu.Reputation
{
	public class MainMenuReputationDialogUpdater : IUpdater
	{
		private readonly List<IUpdater> _updaters;

		public MainMenuReputationDialogUpdater(GlobalModel globalModel, MainMenuScreenContent mainMenuScreenContent, MainMenuGlobalModel mainMenuGlobalModel, GlobalScreenContent globalScreenContent, Transform dialogContainer, InputActions inputActions, InputHandlersManager inputHandlersManager, IRoomConnections roomConnections, IInitedModel regionUserInitedModel, IRegisterDisposable registerDisposable)
		{
		}

		public void Update()
		{
		}
	}
}
