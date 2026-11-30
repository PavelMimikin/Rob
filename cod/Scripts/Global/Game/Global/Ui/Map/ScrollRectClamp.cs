using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;

namespace Game.Global.UI.Map
{
	public class ScrollRectClamp : ScrollRect, IPointerMoveHandler, IEventSystemHandler
	{
		[SerializeField]
		private RectTransform _rectTransform;

		private bool _isDragAvailable;

		private bool _isLocked;

		private PointerEventData _pointerEventData;

		public bool IsDrag { get; private set; }

		public void SetDragAvailable(bool newState)
		{
		}

		public void SetLocked(bool isLocked)
		{
		}

		public override void OnBeginDrag(PointerEventData eventData)
		{
		}

		public override void OnScroll(PointerEventData data)
		{
		}

		public override void OnDrag(PointerEventData eventData)
		{
		}

		public override void OnEndDrag(PointerEventData eventData)
		{
		}

		public void OnPointerMove(PointerEventData eventData)
		{
		}
	}
}
