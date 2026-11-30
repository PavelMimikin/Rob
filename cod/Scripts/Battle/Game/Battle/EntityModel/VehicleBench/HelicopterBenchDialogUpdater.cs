using System;
using System.Collections.Generic;
using Core;
using Core.Pool;
using Core.Updater;
using Game.Battle.Inventory;
using Game.Common;
using Game.Global;
using Inputs;
using Models.Models.InteractRaycast;
using Models.Models.InventoryItemModel;
using UnityEngine;

namespace Game.Battle.EntityModel.VehicleBench
{
	public class HelicopterBenchDialogUpdater : UpdaterPoolItem, IUpdater
	{
		private readonly List<IUpdater> _updaters;

		private InventoryModels _inventoryModels;

		private IDisposable _disposableContent;

		private GlobalModel _globalModel;

		public HelicopterBenchDialogUpdater Init(CurrentInventoryModel.HelicopterBench currentInventoryModel, GlobalScreenContent globalScreenContent, BattleScreenContent battleScreenContent, UpdaterPool updaterPool, Transform canvasParent, DeviceModel deviceModel, InputActions inputActions, List<IUpdater> mainInputUpdaters, GlobalModel globalModel, BattleModel battleModel, InteractRaycastModel interactRaycastModel, IRegisterDisposable registerDisposable)
		{
			return null;
		}

		protected override void Dispose()
		{
		}

		private bool IsDragSuitableHelicopterItem()
		{
			return false;
		}

		private bool IsValidItem(IInventoryItemModel itemModel)
		{
			return false;
		}

		protected override void OnUpdate()
		{
		}

		void IUpdater.Update()
		{
		}
	}
}
