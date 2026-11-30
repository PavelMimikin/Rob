using System;
using UnityEngine;
using UnityEngine.UI;

namespace Kefir.LayoutWrap
{
	public static class LayoutUtilityWrap
	{
		public static float GetMaxSize(RectTransform rect, int axis)
		{
			return 0f;
		}

		public static float GetMaxWidth(RectTransform rect)
		{
			return 0f;
		}

		private static float GetWidth(ILayoutElement e, float parentMax)
		{
			return 0f;
		}

		public static float GetMaxHeight(RectTransform rect)
		{
			return 0f;
		}

		private static float GetHeight(ILayoutElement e, float parentMax)
		{
			return 0f;
		}

		public static float GetMinimalPreferredSize(RectTransform rect, int axis)
		{
			return 0f;
		}

		public static float GetPreferredWidth(RectTransform rect)
		{
			return 0f;
		}

		public static float GetPreferredHeight(RectTransform rect)
		{
			return 0f;
		}

		public static float GetLayoutPropertyMinValue(RectTransform rect, Func<ILayoutElement, float> property, float defaultValue)
		{
			return 0f;
		}
	}
}
