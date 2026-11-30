using UnityEngine;
using UnityEngine.UI;

namespace Game.Global.UI
{
	public static class ScrollRectExtensions
	{
		public static void ScrollToTarget(this ScrollRect scrollRect, RectTransform target)
		{
		}

		public static bool IsVisibleInViewportRect(this RectTransform viewport, RectTransform element)
		{
			return false;
		}
	}
}
