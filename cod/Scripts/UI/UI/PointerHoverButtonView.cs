using UnityEngine;
using UnityEngine.EventSystems;

namespace UI
{
	public class PointerHoverButtonView : MonoBehaviour, IPointerMoveHandler, IEventSystemHandler, IPointerDownHandler, IPointerUpHandler, IPointerClickHandler, IPointerEnterHandler, IPointerExitHandler
	{
		[SerializeField]
		private bool _isTouch;

		public Vector2 HoverPosition { get; private set; }

		public bool IsHover { get; private set; }

		public bool IsTouch { get; private set; }

		public bool IsClickedEvent { get; private set; }

		public void OnPointerMove(PointerEventData eventData)
		{
		}

		public void OnPointerDown(PointerEventData eventData)
		{
		}

		public void OnPointerUp(PointerEventData eventData)
		{
		}

		public void ResetClickEvent()
		{
		}

		private void OnDisable()
		{
		}

		public void OnPointerClick(PointerEventData eventData)
		{
		}

		public void OnPointerEnter(PointerEventData eventData)
		{
		}

		public void OnPointerExit(PointerEventData eventData)
		{
		}
	}
}
