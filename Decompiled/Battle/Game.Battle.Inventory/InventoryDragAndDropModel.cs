using System.Runtime.CompilerServices;
using UnityEngine;

namespace Game.Battle.Inventory;

public class InventoryDragAndDropModel
{
	public int PointerId { get; private set; }

	public bool IsDragStarted { get; private set; }

	public bool IsDragged { get; set; }

	public Vector3 StartPosition
	{
		[CompilerGenerated]
		get
		{
			//IL_0001: Unknown result type (might be due to invalid IL or missing references)
			return field;
		}
		[CompilerGenerated]
		private set
		{
			//IL_0001: Unknown result type (might be due to invalid IL or missing references)
			//IL_0002: Unknown result type (might be due to invalid IL or missing references)
			field = value;
		}
	}

	public Vector3 MovePosition
	{
		[CompilerGenerated]
		get
		{
			//IL_0001: Unknown result type (might be due to invalid IL or missing references)
			return field;
		}
		[CompilerGenerated]
		set
		{
			//IL_0001: Unknown result type (might be due to invalid IL or missing references)
			//IL_0002: Unknown result type (might be due to invalid IL or missing references)
			field = value;
		}
	}

	public IItemMoveContext From { get; private set; }

	public Vector2 ItemPosition
	{
		[CompilerGenerated]
		get
		{
			//IL_0001: Unknown result type (might be due to invalid IL or missing references)
			return field;
		}
		[CompilerGenerated]
		private set
		{
			//IL_0001: Unknown result type (might be due to invalid IL or missing references)
			//IL_0002: Unknown result type (might be due to invalid IL or missing references)
			field = value;
		}
	}

	public Vector2 ItemSize
	{
		[CompilerGenerated]
		get
		{
			//IL_0001: Unknown result type (might be due to invalid IL or missing references)
			return field;
		}
		[CompilerGenerated]
		private set
		{
			//IL_0001: Unknown result type (might be due to invalid IL or missing references)
			//IL_0002: Unknown result type (might be due to invalid IL or missing references)
			field = value;
		}
	}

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
