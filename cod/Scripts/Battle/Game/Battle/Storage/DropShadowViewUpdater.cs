using Core.Pool;
using Core.Updater;
using Game.Battle.Entities.Player.Models;
using Game.Battle.Inventory;
using UnityEngine;

namespace Game.Battle.Storage
{
	public class DropShadowViewUpdater : UpdaterPoolItem, IUpdater
	{
		private DragShadowView _dragShadowView;

		private InventoryShadowAreaModel _inventoryShadowAreaModel;

		private float _cellSize;

		private Vector2 _cellPadding;

		private UseItemDragAndDropModel _useItemDragAndDropViewModel;

		private bool _isVisible;

		private Vector2 _size;

		private bool _isValid;

		private Vector2 _position;

		public DropShadowViewUpdater Init(DragShadowView dragShadowView, InventoryShadowAreaModel inventoryShadowAreaModel, float cellSize, Vector2 cellPadding, UseItemDragAndDropModel useItemDragAndDropViewModel)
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
