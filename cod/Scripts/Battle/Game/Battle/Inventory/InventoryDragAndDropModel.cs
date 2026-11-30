using UnityEngine;

namespace Game.Battle.Inventory
{
	public class InventoryDragAndDropModel
	{
		public int PointerId { get; private set; }

		public bool IsDragStarted { get; private set; }

		public bool IsDragged { get; set; }

		public Vector3 StartPosition { get; private set; }

		public Vector3 MovePosition { get; set; }

		public IItemMoveContext From { get; private set; }

		public Vector2 ItemPosition { get; private set; }

		public Vector2 ItemSize { get; private set; }

		public IItemMoveContext Hover { get; private set; }

		public RectTransform HoverRectTransform { get; private set; }

		public bool IsScrollStarted { get; private set; }

		public void SetHover(IItemMoveContext hover, RectTransform rectTransform)
		{
		}

		public void ClearHover()
		{
		}

		public void StartDrag(Vector3 viewPosition, int pointerId, Vector2 itemPosition, Vector2 itemSize, IItemMoveContext from)
		{
		}

		public void StopDrag()
		{
		}

		public void StartScroll(int pointerId)
		{
		}

		public void StopScroll()
		{
		}

		public void Clear()
		{
		}
	}
}
