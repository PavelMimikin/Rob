using System;
using Core;
using Core.Pool;
using Core.Updater;
using Game.Common;
using Game.Global;
using Game.Global.Models.Screens;
using Game.Global.SkinCenter;
using Game.Global.UI;
using Game.Global.UserInited;
using Game.Shared;
using Game.Shared.Models.Screens;
using GameStates;
using Inputs;
using Network.Config;
using Network.Connections;

namespace Game.Battle
{
	public class StartGameScreenFactory : ScreenFactory
	{
		private readonly GlobalModel _globalModel;

		private readonly NetworkStatusModel _networkStatusModel;

		private readonly IInitedModel _regionUserInitedModel;

		private readonly StartGameScreenContent _startGameScreenContent;

		private readonly GlobalScreenContent _globalScreenContent;

		private readonly InputActions _inputActions;

		private readonly InputHandlersManager _inputHandlersManager;

		private readonly UiContainersView _uiContainersView;

		private readonly IRoomConnections _roomConnections;

		private readonly SkinCenterModel _userSkinCenterModel;

		private readonly ConnectionState _connectionState;

		private readonly BuiltInScreenContent _builtInScreenContent;

		private readonly GameConfig _gameConfig;

		private readonly UpdaterPool _updaterPool;

		private readonly StartGameModel _startGameModel;

		public StartGameScreenFactory(GlobalModel globalModel, NetworkStatusModel networkStatusModel, IInitedModel regionUserInitedModel, StartGameScreenContent startGameScreenContent, GlobalScreenContent globalScreenContent, InputActions inputActions, InputHandlersManager inputHandlersManager, UiContainersView uiContainersView, IRoomConnections roomConnections, SkinCenterModel userSkinCenterModel, ConnectionState connectionState, BuiltInScreenContent builtInScreenContent, GameConfig gameConfig, StartGameModel startGameModel, UpdaterPool updaterPool)
		{
		}

		private void Add(ScreenModel model, Func<ValueTuple<IUpdater, IRegisterDisposable>> action)
		{
		}

		private ValueTuple<IUpdater, IRegisterDisposable> CreateCharacterCustomizationDialog()
		{
			return default(ValueTuple<IUpdater, IRegisterDisposable>);
		}

		private ValueTuple<IUpdater, IRegisterDisposable> CreateModalDialog()
		{
			return default(ValueTuple<IUpdater, IRegisterDisposable>);
		}

		private ValueTuple<IUpdater, IRegisterDisposable> CreateSettingDialog()
		{
			return default(ValueTuple<IUpdater, IRegisterDisposable>);
		}
	}
}
