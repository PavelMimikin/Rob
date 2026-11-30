using System.Collections.Generic;
using Core;
using Core.Updater;
using Game.Common;
using Game.Global;
using Game.Global.UI;
using Game.Global.UserInited;
using Game.Shared;
using GameStates;
using Inputs;
using Network.Config;
using Network.Connections;

namespace Game.MainMenu
{
	public class MainMenuScreenUpdater : IUpdater
	{
		private readonly List<IUpdater> _updaters;

		private readonly List<IUpdater> _introUpdater;

		private readonly MainMenuScreenFactory _mainMenuScreenFactory;

		private readonly MainMenuModel _mainMenuModel;

		public MainMenuScreenUpdater(GlobalModel globalModel, MainMenuGlobalModel mainMenuGlobalModel, MainMenuScreenContent content, InputActions inputActions, InputHandlersManager inputs, IRegisterDisposable disposable, NetworkStatusModel networkStatusModel, ConnectionState connectionState, BuiltInScreenContent builtInScreenContent, GlobalScreenContent globalScreenContent, UiContainersView uiContainersView, IRoomConnections roomConnections, IInitedModel regionUserInitedModel, GameConfig gameConfig)
		{
		}

		public void Update()
		{
		}
	}
}
