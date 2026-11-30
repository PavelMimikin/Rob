using System.Collections.Generic;
using Core;
using Core.Pool;
using Core.Updater;
using Game.Battle.EntityModel.Player;
using Game.Battle.Inventory;
using Game.Common;
using Game.Global;
using Game.Global.UI.Tooltip;
using Models.Models.InventoryModel;
using UnityEngine;

namespace Game.Battle.Laptop.ShopBuy
{
	public class LaptopShopBuyUpdater : IUpdater
	{
		private readonly IUpdater _traderUpdater;

		public LaptopShopBuyUpdater(GlobalModel globalModel, BattleModel battleModel, CurrentInventoryModel.Trader currentInventoryModel, LaptopDialogView view, GlobalScreenContent globalScreenContent, BattleScreenContent battleScreenContent, UpdaterPool updaterPool, InventoryScreenContent inventoryScreenContent, List<IInventoryItemMoveContext> itemMoveContexts, IInventoryModel inventoryModel, InventoryUiView inventoryUIView, Transform dialogContainer, LaptopViewDescriptions laptopViewDescriptions, ItemTooltipView tooltipView, InputActions inputActions, Camera uiCamera, PlayerEntityModel playerEntityModel, IRegisterDisposable registerDisposable)
		{
		}

		public void Update()
		{
		}
	}
}
