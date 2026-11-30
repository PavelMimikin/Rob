using UnityEngine;

namespace Utils.TweenAnimation
{
	[RequireComponent(typeof(CanvasGroup))]
	public class AlphaCanvasGroupTweenAnimation : FloatTweenAnimation
	{
		private CanvasGroup _canvasGroup;

		private CanvasGroup CanvasGroup
		{
			get
			{
				return null;
			}
		}

		protected override void SetValue(float value)
		{
		}
	}
}
