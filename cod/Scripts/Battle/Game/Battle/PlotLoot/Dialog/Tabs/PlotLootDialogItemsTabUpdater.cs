using System.Collections.Generic;
using ClientCore.DataModel;
using Core;
using Core.Pool;
using Core.Updater;
using Game.Battle.Inventory;
using Game.Battle.PlotLoot.Dialog.View;
using Game.Common;
using Game.Global;
using Game.Global.TooltipMini;
using Game.Shared.Models;
using UnityEngine;

namespace Game.Battle.PlotLoot.Dialog.Tabs
{
	public class PlotLootDialogItemsTabUpdater : UpdaterPoolItem, IUpdater
	{
		private readonly List<IUpdater> _dynamicUpdater;

		private readonly CompositeUpdater _dynamicInputUpdater;

		private readonly List<IUpdater> _dynamicInputUpdaterList;

		private CurrentInventoryModel.PlotLoot _currentInventoryModel;

		private PlotLootDialogModel _model;

		private BattleModel _battleModel;

		private BattleScreenContent _battleScreenContent;

		private GlobalScreenContent _globalScreenContent;

		private UpdaterPool _updaterPool;

		private InventoryScreenContent _inventoryScreenContent;

		private PlotLootDialogView _view;

		private Camera _uiCamera;

		private List<IUpdater> _mainInputUpdaters;

		private IUpdater _updater;

		private IRegisterDisposable _registerDisposable;

		private IRegisterDisposable _ownDisposable;

		private int _currentPageIndex;

		private InputActions.BattleActions _actions;

		private PersonalNotificationModel _personalNotificationModel;

		private TooltipMiniModel _tooltipMiniModel;

		public PlotLootDialogItemsTabUpdater Init(CurrentInventoryModel.PlotLoot currentInventoryModel, IDataModel inventoryDataModel, PlotLootDialogModel model, GlobalModel globalModel, BattleModel battleModel, BattleScreenContent battleScreenContent, GlobalScreenContent globalScreenContent, UpdaterPool updaterPool, InventoryScreenContent inventoryScreenContent, InputActions inputActions, PlotLootDialogView view, Camera uiCamera, List<IUpdater> mainInputUpdaters)
		{
			return null;
		}

		protected override void Dispose()
		{
		}

		protected override void OnUpdate()
		{
		}

		private void CreateDynamicUpdaters()
		{
		}

		void IUpdater.Update()
		{
		}
	}
}
