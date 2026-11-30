using System;
using System.Collections.Generic;
using Core.Pool;
using Core.Updater;
using Game.Battle.BattleScreenContentModels;
using Game.Battle.EntityModel.BattleCharacter.Equipment;
using Game.Battle.EntityModel.Player;
using Game.Battle.ShopSplit;
using Game.Global.TooltipMini;
using Game.Global.UI.Tooltip;
using Game.Shared.Models;
using Models.Models.InventoryModel;
using UnityEngine;

namespace Game.Battle.Inventory
{
	public class DropAreaInputUpdater : UpdaterPoolItem, IUpdater
	{
		private ScrolledCellsUiView _inventoryCellsUiView;

		private InventoryDragAndDropModel _inventoryDragModel;

		private PlayerClientModel _playerClientModel;

		private List<IInventoryItemMoveContext> _itemMoveContexts;

		private IInventoryModel _inventoryModel;

		private InputActions.BattleActions _battleActions;

		private InventorySelectedModel _inventorySelectedModel;

		private ItemSplitModel _itemSplitModel;

		private UseItemsRule _useItemsRule;

		private PersonalNotificationModel _personalNotificationModel;

		private NotificationError _notificationError;

		private TooltipModel _tooltipModel;

		private TooltipMiniModel _tooltipMiniModel;

		private Camera _uiCamera;

		private ShopSplitModel _shopSplitModel;

		private ItemMoveModel _itemMoveModel;

		public DropAreaInputUpdater Init(InventoryModels inventoryModels, PlayerClientModel playerClientModel, List<IInventoryItemMoveContext> itemMoveContexts, IInventoryModel inventoryModel, ScrolledCellsUiView inventoryCellsUiView, InputActions.BattleActions battleActions, PersonalNotificationModel personalNotificationModel, NotificationError notificationError, TooltipModel tooltipModel, TooltipMiniModel tooltipMiniModel, Camera uiCamera)
		{
			return null;
		}

		protected override void Dispose()
		{
		}

		protected override void OnUpdate()
		{
		}

		private bool IsSplitAction(IItemMoveContext toContext)
		{
			return false;
		}

		private ValueTuple<int, int> GetSlotCoordinates(DropAreaView dropAreaView)
		{
			return default(ValueTuple<int, int>);
		}

		private bool IsSlotsOccupiedByItemWithCoordinates(int x, int y, out IItemMoveContext toContext)
		{
			toContext = null;
			return false;
		}

		void IUpdater.Update()
		{
		}
	}
}
