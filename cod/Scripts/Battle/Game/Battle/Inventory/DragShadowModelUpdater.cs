using System.Collections.Generic;
using Core.Pool;
using Core.Updater;
using Game.Battle.Entities.Player.Models;
using Game.Battle.EntityModel.BattleCharacter.Equipment;
using Models.Models.InventoryModel;
using UnityEngine;

namespace Game.Battle.Inventory
{
	public class DragShadowModelUpdater : UpdaterPoolItem, IUpdater
	{
		private List<IInventoryItemMoveContext> _itemMoveContexts;

		private IInventoryModel _inventoryModel;

		private InventoryShadowAreaModel _shadowAreaModel;

		private InventoryDragAndDropModel _model;

		private float _cellSize;

		private RectTransform _areaTransform;

		private UseItemsRule _useItemsRule;

		private Camera _uiCamera;

		private int _lastX;

		private int _lastY;

		public DragShadowModelUpdater Init(List<IInventoryItemMoveContext> itemMoveContexts, IInventoryModel inventoryModel, InventoryShadowAreaModel shadowAreaModel, InventoryDragAndDropModel model, float cellSize, RectTransform areaTransform, UseItemsRule useItemsRule, Camera uiCamera)
		{
			return null;
		}

		protected override void Dispose()
		{
		}

		protected override void OnUpdate()
		{
		}

		private void UpdateDragShadow()
		{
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
