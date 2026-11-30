using UnityEngine;
using UnityEngine.UI;

namespace UI
{
	public class ContentSizeFitterWithBind : ContentSizeFitter
	{
		[SerializeField]
		private RectTransform _bindRectTransform;

		private RectTransform _rectTransform;

		public override void SetLayoutVertical()
		{
		}

		public override void SetLayoutHorizontal()
		{
		}

		private void UpdateBind()
		{
		}
	}
}
