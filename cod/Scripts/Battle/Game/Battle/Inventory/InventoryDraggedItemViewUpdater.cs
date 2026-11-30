using Content;
using Content.Disposable;
using Core.Pool;
using Core.Updater;
using Game.Common;
using Game.Global.Inventory;
using Game.Global.TooltipMini;
using Game.Global.UI.Tooltip;
using UnityEngine;

namespace Game.Battle.Inventory
{
	public class InventoryDraggedItemViewUpdater : UpdaterPoolItem, IUpdater
	{
		private InventoryDragAndDropModel _model;

		private InventoryItemViewDescriptions _viewDescriptions;

		private InventoryItemTypeViewDescriptions _itemTypeViewDescriptions;

		private float _cellSize;

		private Vector2 _cellPadding;

		private TooltipModel _tooltipModel;

		private TooltipMiniModel _tooltipMiniModel;

		private IComponentInstantiateContent<DragItemView> _itemContent;

		private Transform _canvasParent;

		private InventorySelectedModel _inventorySelectedModel;

		private Camera _uiCamera;

		private GameObject _uiEmitter;

		private IDisposableContent<DragItemView> _disposableContent;

		public InventoryDraggedItemViewUpdater Init(InventoryModels inventoryModels, GlobalScreenContent globalScreenContent, IComponentInstantiateContent<DragItemView> itemContent, Transform canvasParent, InventoryUiView inventoryUiView, BattleModel battleModel, TooltipMiniModel tooltipMiniModel, Camera uiCamera, GameObject uiEmitter)
		{
			return null;
		}

		protected override void Dispose()
		{
		}

		protected override void OnUpdate()
		{
		}

		private void SetItemPosition(DragItemView item, Vector3 movePosition)
		{
		}

		private void DisposeContent()
		{
		}

		void IUpdater.Update()
		{
		}
	}
}
