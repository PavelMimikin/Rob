using UnityEngine;
using UnityEngine.EventSystems;

namespace UI
{
	public class DraggableItemView : MonoBehaviour, IBeginDragHandler, IEventSystemHandler, IDragHandler, IEndDragHandler
	{
		private int _pointerId;

		public bool IsBeginDrag { get; private set; }

		public bool IsDrag { get; private set; }

		public bool IsEndDrag { get; private set; }

		public PointerEventData LastPointerEventData { get; private set; }

		private bool IsDragStarted
		{
			get
			{
				return false;
			}
		}

		public void OnBeginDrag(PointerEventData eventData)
		{
		}

		public void OnDrag(PointerEventData eventData)
		{
		}

		public void OnEndDrag(PointerEventData eventData)
		{
		}

		private void SaveData(PointerEventData eventData)
		{
		}

		public void Clear()
		{
		}

		private void OnDisable()
		{
		}
	}
}
