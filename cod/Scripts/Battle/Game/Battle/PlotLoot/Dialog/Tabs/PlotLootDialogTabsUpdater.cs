using System.Collections.Generic;
using ClientCore.DataModel;
using Core;
using Core.Pool;
using Core.Updater;
using Game.Battle.Inventory;
using Game.Battle.PlotLoot.Dialog.View;
using Game.Common;
using Game.Global;
using UnityEngine;

namespace Game.Battle.PlotLoot.Dialog.Tabs
{
	public class PlotLootDialogTabsUpdater : UpdaterPoolItem, IUpdater
	{
		private readonly List<IUpdater> _updater;

		private IDataModel _inventoryDataModel;

		private PlotLootDialogModel _dialogModel;

		private long _dataTickIndex;

		public PlotLootDialogTabsUpdater Init(CurrentInventoryModel.PlotLoot currentInventoryModel, IDataModel inventoryDataModel, PlotLootDialogModel dialogModel, GlobalModel globalModel, BattleModel battleModel, GlobalScreenContent globalScreenContent, BattleScreenContent battleScreenContent, UpdaterPool updaterPool, InventoryScreenContent inventoryScreenContent, InputActions inputActions, PlotLootDialogView view, Camera uiCamera, List<IUpdater> mainInputUpdaters, BusySlotsModel busySlotsModel, IRegisterDisposable registerDisposable)
		{
			return null;
		}

		protected override void Dispose()
		{
		}

		protected override void OnUpdate()
		{
		}

		private void UpdateItemsCounts()
		{
		}

		private void UpdateCargosCount()
		{
		}

		void IUpdater.Update()
		{
		}
	}
}
