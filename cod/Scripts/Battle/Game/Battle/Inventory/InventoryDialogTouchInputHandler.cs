using System.Collections.Generic;
using Core;
using Core.Pool;
using Core.Updater;
using Game.Common;
using Game.Global;
using Game.Global.UI.Tooltip;
using Models.Models.InventoryModel;
using UnityEngine;

namespace Game.Battle.Inventory
{
	public class InventoryDialogTouchInputHandler : IUpdater
	{
		private readonly InventoryDialogModel _dialogModel;

		private readonly IUpdater _updater;

		public InventoryDialogTouchInputHandler(TouchInventoryDialogView inventoryDialogView, InputActions inputActions, GlobalModel globalModel, BattleModel battleModel, Camera uiCamera, List<IInventoryItemMoveContext> itemMoveContexts, IInventoryModel inventoryModel, ItemTooltipView tooltipView, BattleScreenContent battleScreenContent, GlobalScreenContent globalScreenContent, UpdaterPool updaterPool, IRegisterDisposable registerDisposable)
		{
		}

		private void OnCloseDialog()
		{
		}

		public void Update()
		{
		}
	}
}
