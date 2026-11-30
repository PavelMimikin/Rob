using UnityEngine;
using UnityEngine.EventSystems;

namespace Game.Global.UI.Camera
{
	[DefaultExecutionOrder(-100)]
	public class CameraHoverInputView : MonoBehaviour, IPointerMoveHandler, IEventSystemHandler, IPointerEnterHandler, IPointerExitHandler
	{
		public Vector2 ScreenPosition { get; private set; }

		public bool IsHover { get; private set; }

		public void OnPointerMove(PointerEventData eventData)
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
