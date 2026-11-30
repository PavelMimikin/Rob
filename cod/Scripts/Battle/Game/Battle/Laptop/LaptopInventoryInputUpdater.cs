using System.Collections.Generic;
using Core;
using Core.Pool;
using Core.Updater;
using Game.Battle.Inventory;
using Game.Common;
using Game.Global;
using Game.Global.UI.Tooltip;
using Models.Models.InventoryModel;
using Network.Connection;
using UnityEngine;

namespace Game.Battle.Laptop
{
	public class LaptopInventoryInputUpdater : IUpdater
	{
		private readonly IUpdater _clickableItemsUpdater;

		private readonly IUpdater _hoverableItemsUpdater;

		private readonly InventoryUIInputHandler _inventoryUIInputHandler;

		public LaptopInventoryInputUpdater(GlobalModel globalModel, BattleModel battleModel, CurrentInventoryModel.Trader currentInventoryModel, List<IInventoryItemMoveContext> itemMoveContexts, IInventoryModel inventoryModel, InputActions inputActions, LaptopDialogView view, ItemTooltipView tooltipView, BattleScreenContent battleScreenContent, GlobalScreenContent globalScreenContent, Camera uiCamera, IRoomConnection roomConnection, UpdaterPool updaterPool, IRegisterDisposable registerDisposable)
		{
		}

		public void Update()
		{
		}
	}
}
