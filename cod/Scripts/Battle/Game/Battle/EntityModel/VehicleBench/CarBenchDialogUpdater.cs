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
	public class CarBenchDialogUpdater : UpdaterPoolItem, IUpdater
	{
		private readonly List<IUpdater> _updaters;

		private readonly Func<bool> _isDragSuitableCarItem;

		private static readonly Func<IInventoryItemModel, bool> _isValidItem;

		private InventoryModels _inventoryModels;

		private IDisposable _disposableContent;

		private GlobalModel _globalModel;

		public CarBenchDialogUpdater Init(CurrentInventoryModel.CarBench currentInventoryModel, GlobalModel globalModel, BattleModel battleModel, GlobalScreenContent globalScreenContent, BattleScreenContent battleScreenContent, UpdaterPool updaterPool, Transform canvasParent, DeviceModel deviceModel, InputActions inputActions, List<IUpdater> mainInputUpdaters, InteractRaycastModel interactRaycastModel, IRegisterDisposable registerDisposable)
		{
			return null;
		}

		protected override void Dispose()
		{
		}

		private bool IsDragSuitableCarItem()
		{
			return false;
		}

		private static bool IsValidItem(IInventoryItemModel itemModel)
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
