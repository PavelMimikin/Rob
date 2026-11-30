using System.Collections.Generic;
using Core;
using Core.Pool;
using Core.Updater;
using Game.Common;
using Game.Global;
using Game.Global.UI.Tooltip;
using Game.Shared.Models.Screens;
using Models.Models.InventoryModel;
using UnityEngine;

namespace Game.Battle.Inventory
{
	public class InventoryUIInputHandler : IUpdater
	{
		private readonly IUpdater _updater;

		public InventoryUIInputHandler(InventoryUiView inventoryUiView, InputActions inputActions, GlobalModel globalModel, BattleModel battleModel, InventoryModels inventoryModels, CurrentInventoryModel currentInventoryModel, List<IInventoryItemMoveContext> itemMoveContexts, IInventoryModel inventoryModel, ItemTooltipView tooltipView, BattleScreenContent battleScreenContent, GlobalScreenContent globalScreenContent, IScreenModel inventoryScreenModel, Camera uiCamera, UpdaterPool updaterPool, IRegisterDisposable registerDisposable)
		{
		}

		public void Update()
		{
		}
	}
}
