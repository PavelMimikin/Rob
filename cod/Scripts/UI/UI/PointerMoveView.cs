using UnityEngine;
using UnityEngine.EventSystems;

namespace UI
{
	public class PointerMoveView : MonoBehaviour, IPointerMoveHandler, IEventSystemHandler, IPointerEnterHandler, IPointerExitHandler
	{
		public bool IsHover { get; private set; }

		public bool IsPointerMove { get; private set; }

		public bool IsPointerEnter { get; private set; }

		public bool IsPointerExit { get; private set; }

		public void OnPointerMove(PointerEventData eventData)
		{
		}

		public void OnPointerEnter(PointerEventData eventData)
		{
		}

		public void OnPointerExit(PointerEventData eventData)
		{
		}

		public void ResetView()
		{
		}
	}
}
