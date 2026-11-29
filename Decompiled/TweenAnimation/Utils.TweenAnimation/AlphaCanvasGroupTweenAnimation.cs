using UnityEngine;

namespace Utils.TweenAnimation;

[RequireComponent(typeof(CanvasGroup))]
public class AlphaCanvasGroupTweenAnimation : FloatTweenAnimation
{
	private CanvasGroup _canvasGroup;

	private CanvasGroup CanvasGroup => null;

	protected override void SetValue(float value)
	{
	}
}
