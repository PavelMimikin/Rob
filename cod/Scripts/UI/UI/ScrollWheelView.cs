using UnityEngine;
using UnityEngine.EventSystems;

namespace UI
{
	public class ScrollWheelView : MonoBehaviour, IScrollHandler, IEventSystemHandler
	{
		public int Direction { get; private set; }

		public void OnScroll(PointerEventData eventData)
		{
		}

		private void LateUpdate()
		{
		}

		private void OnDisable()
		{
		}
	}
}
