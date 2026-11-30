using UnityEngine;
using UnityEngine.EventSystems;

namespace Game.Global.UI.Camera
{
	[DefaultExecutionOrder(-100)]
	public class CameraClickInputView : MonoBehaviour, IPointerUpHandler, IEventSystemHandler, IPointerDownHandler, IBeginDragHandler, IEndDragHandler
	{
		private const float _clickTime = 0.2f;

		private int _pointerIdForClick;

		private float _pointerDownTime;

		public Vector2 ScreenPosition { get; private set; }

		public bool IsClicked { get; private set; }

		public void OnPointerUp(PointerEventData eventData)
		{
		}

		public void OnPointerDown(PointerEventData eventData)
		{
		}

		public void OnBeginDrag(PointerEventData eventData)
		{
		}

		public void OnEndDrag(PointerEventData eventData)
		{
		}

		private void LateUpdate()
		{
		}
	}
}
