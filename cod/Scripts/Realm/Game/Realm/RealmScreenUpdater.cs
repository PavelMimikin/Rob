using System;
using System.Collections.Generic;
using Core;
using Core.Updater;
using Game.Common;
using Game.Global;
using Game.Global.Inventory;
using Game.Global.UI;
using Game.Shared;
using GameStates;
using Inputs;
using Network.Config;
using Network.Connections;

namespace Game.Realm
{
	public class RealmScreenUpdater : IUpdater
	{
		private readonly List<IUpdater> _updaters;

		public RealmScreenUpdater(GlobalModel globalModel, RealmScreenContent content, InputActions inputActions, InputHandlersManager inputs, NetworkStatusModel networkStatusModel, GlobalScreenContent globalScreenContent, BuiltInScreenContent builtInScreenContent, IRoomConnections roomConnections, RoomConnectionInfo regionUserConnectionInfo, UiContainersView uiContainersView, GameConfig gameConfig, InventoryItemViewDescriptions inventoryItemViewDescriptions, InventoryItemTypeViewDescriptions inventoryItemTypeViewDescriptions, Action<RealmModel> registerRealmModelForTesters, IRegisterDisposable disposable)
		{
		}

		public void Update()
		{
		}
	}
}
