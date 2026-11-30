using System;
using Core;
using Core.Updater;
using Framework.Core.Now;
using Game.Common;
using Game.Global;
using Game.Global.UI;
using Game.Global.UserInited;
using Game.Shared;
using Game.Shared.Models.Screens;
using GameStates;
using Inputs;
using Models.References.Location;
using Network.Config;
using Network.Connections;
using UnityEngine;

namespace Game.Battle
{
	public class BattleScreenUpdater : IUpdater
	{
		private readonly GameObject _mainEventObject;

		private readonly IUpdater _updater;

		public BattleScreenUpdater(INow now, GlobalModel globalModel, IInitedModel regionInitedModel, StartGameModel startGameModel, NetworkStatusModel networkStatusModel, GameObject mainEventObject, BattleScreenContent battleScreenContent, GlobalScreenContent globalScreenContent, BuiltInScreenContent builtInScreenContent, IRoomConnections roomConnections, IRegisterDisposable registerDisposable, InputActions inputActions, InputHandlersManager inputHandlersManager, RoomConnectionInfo battleConnectionInfo, IScreenModel reconnectScreenModel, UiContainersView uiContainersView, Action<BattleModel> registerBattleModelForTesters, LocationDescription location, GameConfig gameConfig)
		{
		}

		public void Update()
		{
		}
	}
}
