using Core.Updater;
using UI;
using UnityEngine.EventSystems;

namespace Game.Battle.Inventory
{
	public class DragItemInputUpdater : IUpdater
	{
		private readonly DraggableItemsModel _draggableItemsModel;

		private readonly InventoryDragAndDropModel _inventoryDragModel;

		private readonly ScrollableItemsModel _scrollableItemsModel;

		private readonly IBattleEntitiesModel _battleEntitiesModel;

		public DragItemInputUpdater(BattleModel battleModel)
		{
		}

		public void Update()
		{
		}

		private void OnEndDrag(DraggableItemView view, IItemMoveContext draggableModel)
		{
		}

		private void OnDrag(DraggableItemView view, IItemMoveContext draggableModel)
		{
		}

		private void OnBeginDrag(IItemMoveContext draggableModel, DraggableItemView view)
		{
		}

		private bool CheckIsBlocked(IItemMoveContext draggableModel)
		{
			return false;
		}

		private bool IsVerticalMove(PointerEventData eventData, float scrollSectorSize)
		{
			return false;
		}
	}
}
