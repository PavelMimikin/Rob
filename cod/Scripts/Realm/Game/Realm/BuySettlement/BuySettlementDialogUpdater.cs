using Core;
using Core.Pool;
using Core.Updater;
using Game.Common;
using Game.Global;
using Game.Global.Inventory;
using Game.Shared;
using Inputs;
using Network.Connections;
using UnityEngine;

namespace Game.Realm.BuySettlement
{
	public class BuySettlementDialogUpdater : IUpdater
	{
		private readonly IUpdater _updater;

		public BuySettlementDialogUpdater(RealmModel realmModel, GlobalModel globalModel, RealmScreenContent realmScreenContent, GlobalScreenContent globalScreenContent, Transform dialogContainer, IRoomConnections roomConnections, InputActions inputActions, InputHandlersManager inputHandlersManager, InventoryItemViewDescriptions inventoryItemViewDescriptions, InventoryItemTypeViewDescriptions inventoryItemTypeViewDescriptions, NetworkStatusModel networkStatusModel, UpdaterPool updaterPool, IRegisterDisposable registerDisposable)
		{
		}

		public void Update()
		{
		}
	}
}
