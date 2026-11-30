using System.Collections.Generic;
using Content.Disposable;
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

namespace Game.Battle.CollectionDialog
{
	public class CollectionDialogUpdater : UpdaterPoolItem, IUpdater
	{
		private readonly List<IUpdater> _updaters;

		private readonly ChangedSlotsInventoryModel _changedSlotsInventoryModel;

		private readonly BusySlotsModel _busySlotsModel;

		private readonly InventoryShadowAreaModel _shadowAreaModel;

		private IDisposableContent<CollectionDialogView> _disposableContent;

		public CollectionDialogUpdater Init(CurrentInventoryModel.CollectionTable currentInventoryModel, GlobalModel globalModel, BattleModel battleModel, IRoomConnection battleRoomConnection, List<IUpdater> mainInputUpdaters, GlobalScreenContent globalScreenContent, BattleScreenContent battleScreenContent, UpdaterPool updaterPool, InteractRaycastModel interactRaycastModel, InputActions inputActions, Transform canvasParent, Camera uiCamera, IRegisterDisposable registerDisposable)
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
