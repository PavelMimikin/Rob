using System.Collections.Generic;
using Core.Pool;
using Core.Updater;
using Game.Battle.Inventory;
using Models.Models.InventoryModel;
using UnityEngine;

namespace Game.Battle.Storage
{
	public class InventoryDragAndDropModelUpdater : UpdaterPoolItem, IUpdater
	{
		private InventoryDragAndDropModel _model;

		private ScrolledCellsUiView _inventoryCellsUiView;

		private List<IInventoryItemMoveContext> _itemMoveContexts;

		private IInventoryModel _inventoryModel;

		private ClickableItemsModel _clickableItemsModel;

		private Camera _uiCamera;

		private float _cellSize;

		private int _lastX;

		private int _lastY;

		private IInventoryItemMoveContext _hover;

		public InventoryDragAndDropModelUpdater Init(InventoryDragAndDropModel model, ScrolledCellsUiView inventoryCellsUiView, List<IInventoryItemMoveContext> itemMoveContexts, IInventoryModel inventoryModel, ClickableItemsModel clickableItemsModel, Camera uiCamera)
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
