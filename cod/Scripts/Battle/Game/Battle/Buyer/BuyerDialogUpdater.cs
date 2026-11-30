using System;
using System.Collections.Generic;
using Core;
using Core.Pool;
using Core.Updater;
using Game.Battle.Entities.Player.Models;
using Game.Battle.Inventory;
using Game.Common;
using Game.Global;
using Models.Models.InteractRaycast;
using Network.Connection;
using UnityEngine;

namespace Game.Battle.Buyer
{
	public class BuyerDialogUpdater : UpdaterPoolItem, IUpdater
	{
		private readonly List<IUpdater> _updaters;

		private readonly InventoryShadowAreaModel _buyerShadowAreaModel;

		private readonly ChangedSlotsInventoryModel _changedSlotsInventoryModel;

		private readonly BuyerDialogModel _buyerDialogModel;

		private readonly BusySlotsModel _busySlotsModel;

		private IDisposable _disposableContent;

		public BuyerDialogUpdater Init(CurrentInventoryModel.Buyer buyer, GlobalModel globalModel, BattleModel battleModel, List<IUpdater> mainInputUpdaters, BattleScreenContent battleScreenContent, GlobalScreenContent globalScreenContent, UpdaterPool updaterPool, Transform canvasParent, InputActions inputActions, Camera uiCamera, IRoomConnection battleRoomConnection, InteractRaycastModel interactRaycastModel, IRegisterDisposable registerDisposable)
		{
			return null;
		}

		protected override void Dispose()
		{
		}

		protected override void OnUpdate()
		{
		}

		void IUpdater.Update()
		{
		}
	}
}
