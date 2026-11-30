using System.Collections.Generic;
using Core.Pool;
using Core.Updater;
using Game.Battle.Entities.Player.Models;
using Models.Models.InventoryModel;
using UnityEngine;

namespace Game.Battle.Inventory
{
	public class InventoryDragShadowValidModelUpdater : UpdaterPoolItem, IUpdater
	{
		private List<IInventoryItemMoveContext> _itemMoveContexts;

		private IInventoryModel _inventoryModel;

		private InventoryIntention _inventoryIntention;

		private InventoryShadowAreaModel _shadowAreaModel;

		private InventoryDragAndDropModel _model;

		private Vector2Int _slotPosition;

		public InventoryDragShadowValidModelUpdater Init(List<IInventoryItemMoveContext> itemMoveContexts, IInventoryModel inventoryModel, InventoryIntention inventoryIntention, InventoryShadowAreaModel shadowAreaModel, InventoryDragAndDropModel model)
		{
			return null;
		}

		protected override void Dispose()
		{
		}

		protected override void OnUpdate()
		{
		}

		private bool UpdateState(Vector2Int slotPosition)
		{
			return false;
		}

		void IUpdater.Update()
		{
		}
	}
}
