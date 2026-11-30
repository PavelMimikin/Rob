using UnityEngine.EventSystems;
using UnityEngine.UI;

namespace UI
{
	public class HorizontalWheelScrollRect : ScrollRect
	{
		public override void OnScroll(PointerEventData data)
		{
		}

		private bool IsHorizontalOnly()
		{
			return false;
		}
	}
}
